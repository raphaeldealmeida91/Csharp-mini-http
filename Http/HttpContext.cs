namespace MiniHttp.Http;

public class HttpContext(HttpRequest request)
{
    public HttpRequest Request { get; init; } = request;
    public HttpResponse Response { get; init; } = new HttpResponse();
}