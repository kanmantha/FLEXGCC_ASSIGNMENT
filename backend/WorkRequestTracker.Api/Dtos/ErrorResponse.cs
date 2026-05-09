// Uniform error contract returned by every API error path.
// The frontend can rely on this shape for all error handling.

namespace WorkRequestTracker.Api.Dtos;

/// <summary>
/// Standard error envelope returned to clients.
/// <param name="Type">Machine-readable error category (e.g. "ValidationError", "NotFound").</param>
/// <param name="Title">Human-readable summary of the problem.</param>
/// <param name="Status">HTTP status code duplicated in the body for convenience.</param>
/// <param name="Errors">Optional dictionary of field-level validation errors.</param>
/// </summary>
public record ErrorResponse(
    string Type,
    string Title,
    int Status,
    Dictionary<string, string[]>? Errors = null
);
