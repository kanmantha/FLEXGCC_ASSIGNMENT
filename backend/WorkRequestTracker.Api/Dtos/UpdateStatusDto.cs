// Request DTO for the PATCH endpoint that transitions a work request's status.

using System.ComponentModel.DataAnnotations;

namespace WorkRequestTracker.Api.Dtos;

/// <summary>Payload for updating the status of an existing work request.</summary>
public class UpdateStatusDto
{
    /// <summary>New status value. Must be a valid WorkStatus string.</summary>
    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(New|InProgress|Blocked|Completed)$",
        ErrorMessage = "Status must be New, InProgress, Blocked, or Completed")]
    public string Status { get; set; } = string.Empty;
}
