// Request DTO for appending a note to an existing work request.

using System.ComponentModel.DataAnnotations;

namespace WorkRequestTracker.Api.Dtos;

/// <summary>Payload for adding a note to a work request.</summary>
public class AddNoteDto
{
    /// <summary>The free-text body of the note.</summary>
    [Required(ErrorMessage = "Note content is required")]
    public string Content { get; set; } = string.Empty;
}
