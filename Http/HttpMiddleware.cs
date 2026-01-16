namespace MiniHttp.Http;

public delegate Task MiddlewareDelegate(HttpContext context, Func<Task> next);
