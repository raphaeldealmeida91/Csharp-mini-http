using System.Text.Json;
using MiniHttp.Http;

namespace MiniHttp.Server.Middlewares
{
    public static class JsonMiddleware
    {
        public static MiddlewareDelegate UseJson()
        {
            return async (ctx, next) =>
            {
                await next();
                if (ctx.Response.BodyObject != null && string.IsNullOrEmpty(ctx.Response.Body))
                {
                    ctx.Response.Body = JsonSerializer.Serialize(ctx.Response.BodyObject);
                    ctx.Response.Headers["Content-Type"] = "application/json";
                }
            };
        }
    }
}