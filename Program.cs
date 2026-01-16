// Program.cs
using MiniHttp.Server;
using MiniHttp.Http;
using MiniHttp.Server.Middlewares;

var server = new HttpServer(8080);

server.Use(JsonMiddleware.UseJson());
server.Use(StaticFilesMiddleware.UseStaticFiles("wwwroot"));
server.Use(async (ctx, next) =>
{
    Console.WriteLine($"[Middleware] Request: {ctx.Request.Path}");
    await next();
    Console.WriteLine($"[Middleware] Response: {ctx.Response.StatusCode}");
});

server.Map("GET", "/hello", async ctx =>
{
    ctx.Response.Body = "Hello Route!";
});

server.Map("GET", "/users/{id}", async ctx =>
{
    ctx.Response.Body = $"User ID: {ctx.Request.Headers["id"]}";
});

server.Map("POST", "/submit", async ctx =>
{
    string body = ctx.Request.Headers.TryGetValue("_Body", out var b) ? b : "";
    ctx.Response.Body = $"Received POST body: {body}";
});

server.Map("GET", "/userjson", async ctx =>
{
    ctx.Response.BodyObject = new { Id = 42, Name = "Raphael" };
});

await server.StartAsync();