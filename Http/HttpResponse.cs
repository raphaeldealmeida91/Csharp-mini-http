// Http/HttpResponse.cs
namespace MiniHttp.Http;

using System.Buffers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

public class HttpResponse
{
    public int StatusCode { get; set; } = 200;
    public string ReasonPhrase { get; set; } = "OK";
    public Dictionary<string, string> Headers { get; } = [];
    public string Body { get; set; } = "";
    public object? BodyObject { get; set; }
    public byte[]? BodyBytes { get; set; }

    public HttpResponse()
    {
        Headers["Content-Type"] = "text/plain; charset=utf-8";
    }

    public async Task SendAsync(NetworkStream stream)
    {
        byte[] data;
        if (BodyBytes != null)
        {
            data = BodyBytes;
        }
        else if (BodyObject != null && string.IsNullOrEmpty(Body))
        {
            string json = JsonSerializer.Serialize(BodyObject);
            Body = json;
            Headers["Content-Type"] = "application/json";
            data = Encoding.UTF8.GetBytes(Body);
        }
        else
        {
            data = Encoding.UTF8.GetBytes(Body);
        }

        Headers["Content-Length"] = data.Length.ToString();
        string headerStr = $"HTTP/1.1 {StatusCode} {ReasonPhrase}\r\n" +
                           string.Join("\r\n", Headers.Select(h => $"{h.Key}: {h.Value}")) +
                           "\r\n\r\n";

        byte[] headerBytes = Encoding.UTF8.GetBytes(headerStr);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(headerBytes.Length + data.Length);
        try
        {
            Buffer.BlockCopy(headerBytes, 0, buffer, 0, headerBytes.Length);
            Buffer.BlockCopy(data, 0, buffer, headerBytes.Length, data.Length);

            await stream.WriteAsync(buffer, 0, headerBytes.Length + data.Length);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
        await stream.FlushAsync();
    }
}