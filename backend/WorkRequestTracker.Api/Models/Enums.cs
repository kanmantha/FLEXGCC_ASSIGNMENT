// Enums for the WorkRequest domain.
// Stored as strings in the database for readability over magic integers.

namespace WorkRequestTracker.Api.Models;

/// <summary>Work request priority level.</summary>
public enum Priority { Low, Medium, High }

/// <summary>Lifecycle state of a work request.</summary>
public enum WorkStatus { New, InProgress, Blocked, Completed }
