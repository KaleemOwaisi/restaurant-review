using System.Net;
using System.Text.Json;
using RestaurantReview.API.Exceptions;

namespace RestaurantReview.API.Middleware;

/// <summary>
/// Global exception handler that catches all unhandled exceptions in the pipeline
/// and converts them to structured JSON error responses with appropriate HTTP status codes.
///
/// Exception → HTTP status mapping:
///   AuthenticationFailedException → 401 Unauthorized  (wrong credentials)
///   UnauthorizedAccessException   → 403 Forbidden      (insufficient permissions)
///   KeyNotFoundException          → 404 Not Found
///   ArgumentException             → 400 Bad Request
///   InvalidOperationException     → 409 Conflict
///   Everything else               → 500 Internal Server Error
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            AuthenticationFailedException => (HttpStatusCode.Unauthorized, exception.Message),
            UnauthorizedAccessException   => (HttpStatusCode.Forbidden, "Access denied."),
            KeyNotFoundException          => (HttpStatusCode.NotFound, exception.Message),
            ArgumentException             => (HttpStatusCode.BadRequest, exception.Message),
            InvalidOperationException     => (HttpStatusCode.Conflict, exception.Message),
            _                             => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)statusCode;

        var result = JsonSerializer.Serialize(new
        {
            error = message,
            statusCode = (int)statusCode
        });

        return context.Response.WriteAsync(result);
    }
}
