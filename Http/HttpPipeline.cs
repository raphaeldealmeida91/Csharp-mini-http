// Http/HttpPipeline.cs
using MiniHttp.Http;

namespace MiniHttp.Server
{
    public static class HttpPipeline
    {
        public static Task ExecuteAsync(HttpContext context,
            List<(string Method, string PathTemplate, RequestDelegate Handler)> routes,
            List<MiddlewareDelegate> middlewares)
        {
            RequestDelegate finalHandler = ctx =>
            {
                foreach (var (Method, PathTemplate, Handler) in routes)
                {
                    if (Method == ctx.Request.Method &&
                        RouteMatcher.MatchPath(PathTemplate, ctx.Request.Path, out var parameters))
                    {
                        foreach (var kv in parameters)
                            ctx.Request.Headers[kv.Key] = kv.Value;

                        return Handler(ctx);
                    }
                }

                ctx.Response.StatusCode = 404;
                ctx.Response.ReasonPhrase = "Not Found";
                ctx.Response.Body = "404 - Not Found";
                return Task.CompletedTask;
            };

            Func<Task> pipeline = () => finalHandler(context);

            foreach (var middleware in middlewares.AsEnumerable().Reverse())
            {
                var next = pipeline;
                pipeline = () => middleware(context, next);
            }

            return pipeline();
        }
    }
}