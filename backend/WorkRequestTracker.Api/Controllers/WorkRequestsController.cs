// REST API controller for the Work Request Tracker module.
// Exposes CRUD-like endpoints plus status transitions and note appending.
// All endpoints return structured ErrorResponse on failure.

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkRequestTracker.Api.Data;
using WorkRequestTracker.Api.Dtos;
using WorkRequestTracker.Api.Models;

namespace WorkRequestTracker.Api.Controllers;

[ApiController]
[Route("api/work-requests")]
public class WorkRequestsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkRequestsController(AppDbContext db) => _db = db;

    /// <summary>
    /// GET /api/work-requests
    /// Returns a paginated, filterable, searchable list of work requests.
    /// </summary>
    /// <param name="status">Optional: filter by WorkStatus string.</param>
    /// <param name="search">Optional: substring match on Title or ClientName.</param>
    /// <param name="page">Page number (1-based). Defaults to 1.</param>
    /// <param name="pageSize">Results per page. Defaults to 20.</param>
    [HttpGet]
    public async Task<ActionResult<object>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        // Base query with Notes included so we can return them without extra round-trips
        var query = _db.WorkRequests.Include(w => w.Notes).AsQueryable();

        // Apply status filter if present and valid
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<WorkStatus>(status, out var parsed))
                return BadRequest(new ErrorResponse("BadRequest",
                    $"Invalid status '{status}'. Valid values: New, InProgress, Blocked, Completed", 400));

            query = query.Where(w => w.Status == parsed);
        }

        // Apply search filter if present: matches title OR client name
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(w =>
                w.Title.Contains(search) || w.ClientName.Contains(search));
        }

        // Total count before pagination (for frontend pagination UI)
        var total = await query.CountAsync();

        // Paginated, most-recently-updated-first ordering
        var items = await query
            .OrderByDescending(w => w.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            Items = items.Select(MapToDto),
            Total = total,
            Page = page,
            PageSize = pageSize
        });
    }

    /// <summary>GET /api/work-requests/{id} — returns a single work request by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkRequestDto>> GetById(Guid id)
    {
        var wr = await _db.WorkRequests.Include(w => w.Notes)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wr is null)
            return NotFound(new ErrorResponse("NotFound",
                $"Work request with id '{id}' was not found", 404));

        return Ok(MapToDto(wr));
    }

    /// <summary>POST /api/work-requests — creates a new work request.</summary>
    [HttpPost]
    public async Task<ActionResult<WorkRequestDto>> Create([FromBody] CreateWorkRequestDto dto)
    {
        // Validate model state from DataAnnotations
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ErrorResponse("ValidationError",
                "One or more validation errors occurred", 400, errors));
        }

        // Additional server-side enum parse (belt-and-suspenders with the regex)
        if (!Enum.TryParse<Priority>(dto.Priority, out var priority))
            return BadRequest(new ErrorResponse("BadRequest",
                $"Invalid priority '{dto.Priority}'. Valid values: Low, Medium, High", 400));

        var workRequest = new WorkRequest
        {
            Title = dto.Title,
            ClientName = dto.ClientName,
            Description = dto.Description,
            Priority = priority,
            DueDate = dto.DueDate
        };

        _db.WorkRequests.Add(workRequest);
        await _db.SaveChangesAsync();

        // 201 with Location header pointing to the new resource
        return CreatedAtAction(nameof(GetById), new { id = workRequest.Id }, MapToDto(workRequest));
    }

    /// <summary>
    /// PATCH /api/work-requests/{id}/status
    /// Transitions the work request to a new status.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<WorkRequestDto>> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        // Validate model state
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ErrorResponse("ValidationError",
                "One or more validation errors occurred", 400, errors));
        }

        // Load existing entity
        var wr = await _db.WorkRequests.Include(w => w.Notes)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wr is null)
            return NotFound(new ErrorResponse("NotFound",
                $"Work request with id '{id}' was not found", 404));

        // Validate status string against enum
        if (!Enum.TryParse<WorkStatus>(dto.Status, out var status))
            return BadRequest(new ErrorResponse("BadRequest",
                $"Invalid status '{dto.Status}'. Valid values: New, InProgress, Blocked, Completed", 400));

        // Apply the transition and update the timestamp
        wr.Status = status;
        wr.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(MapToDto(wr));
    }

    /// <summary>
    /// POST /api/work-requests/{id}/notes
    /// Appends a note to an existing work request.
    /// </summary>
    [HttpPost("{id:guid}/notes")]
    public async Task<ActionResult<WorkRequestDto>> AddNote(Guid id, [FromBody] AddNoteDto dto)
    {
        // Validate model state
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ErrorResponse("ValidationError",
                "One or more validation errors occurred", 400, errors));
        }

        // Load existing entity
        var wr = await _db.WorkRequests.Include(w => w.Notes)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wr is null)
            return NotFound(new ErrorResponse("NotFound",
                $"Work request with id '{id}' was not found", 404));

        // Append the note and touch the parent's UpdatedAt
        wr.Notes.Add(new Note
        {
            WorkRequestId = id,
            Content = dto.Content
        });
        wr.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(MapToDto(wr));
    }

    /// <summary>Maps a WorkRequest entity to its public DTO representation.</summary>
    private static WorkRequestDto MapToDto(WorkRequest wr) => new(
        wr.Id, wr.Title, wr.ClientName, wr.Description,
        wr.Priority.ToString(), wr.Status.ToString(),
        wr.DueDate, wr.CreatedAt, wr.UpdatedAt,
        wr.Notes.Select(n => new NoteDto(n.Id, n.Content, n.CreatedAt)).ToList()
    );
}
