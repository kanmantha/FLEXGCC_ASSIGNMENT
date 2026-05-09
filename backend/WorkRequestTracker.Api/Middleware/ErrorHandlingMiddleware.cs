// Global error-handling middleware that catches unhandled exceptions and
// maps them to a consistent ErrorResponse envelope.
// This keeps controllers clean of try/catch boilerplate for common cases.

using System.Net;
using System.Text.Json;
using WorkRequestTracker.Api.Dtos;

namespace WorkRequestTracker.Api.Middleware;

/// <summary>
/// Translates well-known exceptions into structured JSON error responses.
/// Registers as early as possible in the pipeline so it wraps every request.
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
            // Pass the request to the next middleware (i.e. the controller)
            await _next(context);
        }
        catch (KeyNotFoundException ex)
        {
            // Thrown when a requested resource (e.g. by ID) does not exist
            _logger.LogWarning(ex, "Resource not found");
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await WriteErrorResponse(context, "NotFound", ex.Message, 404);
        }
        catch (ArgumentException ex)
        {
            // Thrown when a method receives an invalid argument
            _logger.LogWarning(ex, "Bad request");
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await WriteErrorResponse(context, "BadRequest", ex.Message, 400);
        }
        catch (Exception ex)
        {
            // Catch-all for any unexpected server-side failure
            _logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await WriteErrorResponse(context, "InternalServerError",
                "An unexpected error occurred", 500);
        }
    }

    /// <summary>Serializes an ErrorResponse to JSON and writes it to the response body.</summary>
    private static async Task WriteErrorResponse(HttpContext context, string type, string title, int status)
    {
        context.Response.ContentType = "application/json";
        var response = new ErrorResponse(type, title, status);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            // Match the default ASP.NET Core camelCase policy
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await context.Response.WriteAsync(json);
    }
}
