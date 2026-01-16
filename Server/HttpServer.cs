// Server/HttpServer.cs
namespace MiniHttp.Server;

using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MiniHttp.Http;

public class HttpServer(int port)
{
    private readonly int _port = port;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    private readonly List<(string Method, string PathTemplate, RequestDelegate Handler)> _routes = [];
    private readonly List<MiddlewareDelegate> _middlewares = [];

    public void Map(string method, string pathTemplate, RequestDelegate handler) =>
        _routes.Add((method.ToUpper(), pathTemplate, handler));

    public void Use(MiddlewareDelegate middleware) => _middlewares.Add(middleware);

    public async Task StartAsync(CancellationToken? token = null)
    {
        _listener = new TcpListener(IPAddress.IPv6Any, _port);
        _listener.Server.DualMode = true; 
        _listener.Start();

        _cts = CancellationTokenSource.CreateLinkedTokenSource(token ?? CancellationToken.None);

        Console.WriteLine($"HTTP Server started on port {_port}");

        try
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(_cts.Token);
                _ = HandleClientAsync(client, _cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Server stopped.");
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Stop();
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        {
            stream.ReadTimeout = 10000;  
            stream.WriteTimeout = 10000;  

            bool keepAlive = true;

            using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);

            while (keepAlive && !ct.IsCancellationRequested)
            {
                HttpRequest? request = null;
                try
                {
                    request = await TryParseRequestAsync(reader);
                    if (request == null) break;

                    keepAlive = !request.Headers.TryGetValue("Connection", out var conn) ||
                                !conn.Equals("close", StringComparison.OrdinalIgnoreCase);

                    request.RemoteIp = ((IPEndPoint)client.Client.RemoteEndPoint!).Address;
                    request.ParseQuery();

                    var context = new HttpContext(request);

                    if (request.Method == "POST" || request.Method == "PUT")
                    {
                        await ReadBodyAsync(request, reader);
                    }

                    await HttpPipeline.ExecuteAsync(context, _routes, _middlewares);
                    await context.Response.SendAsync(stream);
                    Console.WriteLine($"[{DateTime.Now}] {request.RemoteIp} {request.Method} {request.Path} User-Agent: {request.UserAgent ?? "-"} Body-Length: {request.Body?.Length ?? 0} Status: {context.Response.StatusCode}");
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    if (request != null)
                    {
                        var errorResponse = new HttpResponse
                        {
                            StatusCode = 500,
                            ReasonPhrase = "Internal Server Error",
                            Body = "500 - Internal Server Error"
                        };
                        await errorResponse.SendAsync(stream);
                    }
                    break;
                }
            }
        }
    }

    private static async Task<HttpRequest?> TryParseRequestAsync(StreamReader reader)
    {
        string? requestLine = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(requestLine)) return null;

        string[] parts = requestLine.Split(' ');
        if (parts.Length != 3) return null;

        var request = new HttpRequest
        {
            Method = parts[0].ToUpper(),
            Path = parts[1],
            HttpVersion = parts[2]
        };

        string? line;
        while (!string.IsNullOrEmpty(line = await reader.ReadLineAsync()))
        {
            int idx = line.IndexOf(':');
            if (idx <= 0) continue;

            string name = line[..idx].Trim();
            string value = line[(idx + 1)..].Trim();
            request.Headers[name] = value;
        }

        return request;
    }

    private static async Task ReadBodyAsync(HttpRequest request, StreamReader reader)
    {
        if (request.Headers.TryGetValue("Content-Length", out var lenStr) &&
            int.TryParse(lenStr, out int len) && len > 0)
        {
            char[] buffer = ArrayPool<char>.Shared.Rent(len);
            try
            {
                int read = await reader.ReadAsync(buffer, 0, len);
                request.Headers["_Body"] = new string(buffer, 0, read);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(buffer);
            }
        }
    }
}