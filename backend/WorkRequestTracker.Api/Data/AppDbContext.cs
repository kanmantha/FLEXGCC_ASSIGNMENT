// Entity Framework Core database context.
// Configures the WorkRequest and Note entity mappings and indexes.

using Microsoft.EntityFrameworkCore;
using WorkRequestTracker.Api.Models;

namespace WorkRequestTracker.Api.Data;

/// <summary>EF Core DbContext for the Work Request Tracker module.</summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Work requests table.</summary>
    public DbSet<WorkRequest> WorkRequests => Set<WorkRequest>();

    /// <summary>Notes table (child of WorkRequests).</summary>
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // --- WorkRequest entity configuration ---
        modelBuilder.Entity<WorkRequest>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Required string columns with length limits
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).IsRequired();

            // Store enums as their string representation for readability
            entity.Property(e => e.Priority)
                .HasConversion<string>()
                .HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // One-to-many: WorkRequest -> Notes, cascade delete
            entity.HasMany(e => e.Notes)
                .WithOne()
                .HasForeignKey(n => n.WorkRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for the two most common query filters
            entity.HasIndex(e => e.Status);       // Filtering by status
            entity.HasIndex(e => e.ClientName);   // Searching by client
        });

        // --- Note entity configuration ---
        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired();
        });
    }
}
