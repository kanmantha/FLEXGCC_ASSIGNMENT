// Response DTOs: immutable records returned by the API.
// Priority and Status are serialised as strings (not enums) so the frontend
// never needs to parse numeric values.

namespace WorkRequestTracker.Api.Dtos;

/// <summary>Public representation of a work request returned to clients.</summary>
public record WorkRequestDto(
    Guid Id,
    string Title,
    string ClientName,
    string Description,
    string Priority,     // "Low" | "Medium" | "High"
    string Status,       // "New" | "InProgress" | "Blocked" | "Completed"
    DateTime DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<NoteDto> Notes
);

/// <summary>Public representation of a single note.</summary>
public record NoteDto(Guid Id, string Content, DateTime CreatedAt);
