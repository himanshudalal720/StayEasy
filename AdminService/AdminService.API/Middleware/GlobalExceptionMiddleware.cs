using System.Net;
using System.Text.Json;

namespace AdminService.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next; _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            var (code, msg) = ex switch
            {
                KeyNotFoundException        => (HttpStatusCode.NotFound, ex.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, ex.Message),
                ArgumentException           => (HttpStatusCode.BadRequest, ex.Message),
                _                           => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = (int)code;
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { statusCode = (int)code, message = msg }));
        }
    }
}
