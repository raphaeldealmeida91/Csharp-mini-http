// Http/Request/HttpRequestParser.cs
using MiniHttp.Http;

namespace MiniHttp.Server
{
    public static class HttpRequestParser
    {
        public static async Task<HttpRequest> ParseAsync(StreamReader reader)
        {
            string? requestLine = await reader.ReadLineAsync();
            if (string.IsNullOrEmpty(requestLine))
                throw new InvalidOperationException("Invalid HTTP request");

            string[] parts = requestLine.Split(' ');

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
    }
}