// Core domain entities for the Work Request Tracker module.
// WorkRequest is the aggregate root; Note is a child collection.

namespace WorkRequestTracker.Api.Models;

/// <summary>Represents a single work request with its full lifecycle data.</summary>
public class WorkRequest
{
    /// <summary>Unique identifier, generated server-side as a GUID.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Short summary of the work requested.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Name of the client who submitted the request.</summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Detailed explanation of what needs to be done.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Triage level: Low, Medium, or High.</summary>
    public Priority Priority { get; set; } = Priority.Medium;

    /// <summary>Current stage in the workflow.</summary>
    public WorkStatus Status { get; set; } = WorkStatus.New;

    /// <summary>Deadline by which the work should be completed.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Timestamp of when the entity was first persisted.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Timestamp of the most recent update to this entity.</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Optional notes attached to this request over time.</summary>
    public List<Note> Notes { get; set; } = new();
}

/// <summary>An individual note attached to a work request.</summary>
public class Note
{
    /// <summary>Unique identifier for this note.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Foreign key back to the parent work request.</summary>
    public Guid WorkRequestId { get; set; }

    /// <summary>The free-text content of the note.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>When this note was added.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
