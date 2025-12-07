using System.Diagnostics;

namespace MyApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

        await _next(context);

        sw.Stop();

        Console.WriteLine($"Response: {context.Response.StatusCode} in {sw.ElapsedMilliseconds}ms");
    }
}
