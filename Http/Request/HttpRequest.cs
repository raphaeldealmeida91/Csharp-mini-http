// Http/Request/HttpRequest.cs
namespace MiniHttp.Http;

using System.Net;

public class HttpRequest
{
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string HttpVersion { get; set; } = string.Empty;

    public Dictionary<string, string> Headers { get; } = [];

    public Dictionary<string, string> Query { get; } = [];

    public IPAddress? RemoteIp { get; internal set; }

    public string? UserAgent => Headers.TryGetValue("User-Agent", out var ua) ? ua : null;

    public string? Host => Headers.TryGetValue("Host", out var host) ? host : null;

    public string? Body => Headers.TryGetValue("_Body", out var body) ? body : null;

    internal void ParseQuery()
    {
        int idx = Path.IndexOf('?');
        if (idx >= 0 && idx < Path.Length - 1)
        {
            string queryStr = Path[(idx + 1)..];
            Path = Path[..idx];

            var pairs = queryStr.Split('&', StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in pairs)
            {
                var kv = pair.Split('=', 2);
                if (kv.Length == 2)
                {
                    Query[kv[0]] = Uri.UnescapeDataString(kv[1]);
                }
            }
        }
    }
}