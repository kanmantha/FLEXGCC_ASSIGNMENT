// Request DTO for creating a new work request.
// Uses DataAnnotations for server-side validation; the controller returns
// a structured ValidationError response when model state is invalid.

using System.ComponentModel.DataAnnotations;

namespace WorkRequestTracker.Api.Dtos;

/// <summary>Payload required to create a new work request.</summary>
public class CreateWorkRequestDto
{
    /// <summary>Short title summarising the work.</summary>
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Name of the requesting client.</summary>
    [Required(ErrorMessage = "Client name is required")]
    [MaxLength(200)]
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Detailed description of the work to be done.</summary>
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Must be one of: Low, Medium, High.</summary>
    [Required(ErrorMessage = "Priority is required")]
    [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High")]
    public string Priority { get; set; } = "Medium";

    /// <summary>Deadline for the work request.</summary>
    [Required(ErrorMessage = "Due date is required")]
    public DateTime DueDate { get; set; }
}
