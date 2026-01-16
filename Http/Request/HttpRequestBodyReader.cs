// Http/Request/HttpRequestBodyReader.cs
using MiniHttp.Http;

namespace MiniHttp.Server
{
    public static class HttpRequestBodyReader
    {
        public static async Task ReadBodyAsync(HttpRequest request, StreamReader reader)
        {
            if (request.Headers.TryGetValue("Content-Length", out var lenStr) &&
                int.TryParse(lenStr, out int len))
            {
                char[] buffer = new char[len];
                await reader.ReadAsync(buffer, 0, len);
                request.Headers["_Body"] = new string(buffer);
            }
        }
    }
}