using System.Net;
using System.Text.Json;

namespace eCommerce.Mvc.UI.CustomMiddlewares;

/// <summary>
/// Global exception handling middleware that catches all unhandled exceptions
/// across the HTTP request pipeline, logs full technical details internally,
/// and returns a friendly, sanitized error message to the client.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log full exception details (Type, Message, StackTrace, Request Info)
            _logger.LogError(ex,
                "[GlobalExceptionMiddleware] Unhandled exception occurred on {Method} {Path}. Message: {Message} | StackTrace: {StackTrace}",
                context.Request.Method,
                context.Request.Path,
                ex.Message,
                ex.StackTrace);

            Console.WriteLine($"[GlobalExceptionMiddleware - LOGGED] {context.Request.Method} {context.Request.Path} threw: {ex.GetType().Name} - {ex.Message}");

            await HandleExceptionAsync(context);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        // Check if client expects JSON (e.g. API/AJAX calls)
        bool isApiOrAjax = context.Request.Headers.Accept.ToString().Contains("application/json") ||
                           context.Request.Path.StartsWithSegments("/api") ||
                           context.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        if (isApiOrAjax)
        {
            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Return a safe, friendly message without leaking internal exceptions or stack traces
            var errorResponse = new
            {
                statusCode = context.Response.StatusCode,
                message = "We're sorry, but an unexpected error occurred while processing your request. Please try again later or contact support."
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
        else
        {
            // For standard browser MVC requests, safely redirect to the friendly Error page
            context.Response.Redirect("/Home/Error");
        }
    }
}
