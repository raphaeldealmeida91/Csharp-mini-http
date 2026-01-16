using MiniHttp.Http;

namespace MiniHttp.Server.Middlewares
{
    public static class StaticFilesMiddleware
    {
        public static MiddlewareDelegate UseStaticFiles(string rootFolder = "wwwroot")
        {
            return async (ctx, next) =>
            {
                string filePath = Path.Combine(rootFolder, ctx.Request.Path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(filePath))
                {
                    byte[] bytes = await File.ReadAllBytesAsync(filePath);
                    ctx.Response.BodyBytes = bytes; 
                    ctx.Response.Headers["Content-Type"] = GetContentType(filePath);
                    ctx.Response.StatusCode = 200;
                    ctx.Response.ReasonPhrase = "OK";
                }
                else
                {
                    await next();
                }
            };
        }

        private static string GetContentType(string filePath)
        {
            return Path.GetExtension(filePath).ToLower() switch
            {
                ".html" => "text/html",
                ".htm" => "text/html",
                ".css" => "text/css",
                ".js" => "application/javascript",
                ".json" => "application/json",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                _ => "application/octet-stream",
            };
        }
    }
}