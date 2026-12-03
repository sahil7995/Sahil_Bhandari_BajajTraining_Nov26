using Microsoft.EntityFrameworkCore;

namespace eCommerce.Mvc.UI.CustomMiddlewares;

public class LoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Before class middleware: {context.Request.Path}");
        await next(context);
        Console.WriteLine($"After class middleware: {context.Response.StatusCode}");
    }
}
