// Application entry point. Configures services, middleware pipeline,
// and ensures the database schema exists on startup.

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WorkRequestTracker.Api.Data;
using WorkRequestTracker.Api.Middleware;
using WorkRequestTracker.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Work Request Tracker API",
        Version = "v1",
        Description = "REST API for managing work requests — create, list, filter, update status, and add notes."
    });

    // Include XML doc comments in Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// Use SQLite for local development. Swap to UseSqlServer for production.
// The database file is created automatically in the project root.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=work_requests.db"));

// Allow the Next.js dev server (localhost:3000) to call this API.
// Tighten this in production to specific allowed origins.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Global error-handling middleware — must be early in the pipeline
app.UseMiddleware<ErrorHandlingMiddleware>();

// Enable Swagger UI (available at /swagger in development)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Work Request Tracker API v1");
    options.RoutePrefix = "swagger";
});

app.UseCors();
app.MapControllers();

// Auto-create tables and seed sample data on startup.
// In production, use EF Core migrations and a proper seed script instead.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // Only seed if the table is empty (prevents duplicates on restart)
    if (!db.WorkRequests.Any())
    {
        var now = DateTime.UtcNow;
        var seedData = new List<WorkRequest>
        {
            new()
            {
                Title = "Redesign landing page",
                ClientName = "Acme Corp",
                Description = "Update the homepage hero section and CTA buttons to match new brand guidelines",
                Priority = Priority.High,
                Status = WorkStatus.InProgress,
                DueDate = new DateTime(2026, 6, 1),
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-1),
                Notes = new List<Note>
                {
                    new() { Content = "Design mockups approved by client", CreatedAt = now.AddDays(-3) }
                }
            },
            new()
            {
                Title = "API rate limiting implementation",
                ClientName = "Globex Inc",
                Description = "Add rate limiting to all public API endpoints to prevent abuse",
                Priority = Priority.High,
                Status = WorkStatus.New,
                DueDate = new DateTime(2026, 5, 20),
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2)
            },
            new()
            {
                Title = "Migrate database to SQL Server",
                ClientName = "Initech",
                Description = "Move from SQLite to SQL Server for production readiness",
                Priority = Priority.Medium,
                Status = WorkStatus.Blocked,
                DueDate = new DateTime(2026, 7, 15),
                CreatedAt = now.AddDays(-10),
                UpdatedAt = now.AddDays(-1),
                Notes = new List<Note>
                {
                    new() { Content = "Blocked on DBA approval for server provisioning", CreatedAt = now.AddDays(-4) }
                }
            },
            new()
            {
                Title = "User onboarding flow",
                ClientName = "Umbrella Co",
                Description = "Design and implement a guided onboarding wizard for new users",
                Priority = Priority.Medium,
                Status = WorkStatus.New,
                DueDate = new DateTime(2026, 6, 30),
                CreatedAt = now.AddDays(-7),
                UpdatedAt = now.AddDays(-7)
            },
            new()
            {
                Title = "Fix login redirect bug",
                ClientName = "Acme Corp",
                Description = "Users are not redirected to the dashboard after successful login on mobile devices",
                Priority = Priority.Low,
                Status = WorkStatus.Completed,
                DueDate = new DateTime(2026, 5, 25),
                CreatedAt = now.AddDays(-14),
                UpdatedAt = now.AddDays(-2),
                Notes = new List<Note>
                {
                    new() { Content = "Root cause identified: missing returnUrl parameter in mobile nav", CreatedAt = now.AddDays(-10) },
                    new() { Content = "Fix deployed to staging, awaiting QA sign-off", CreatedAt = now.AddDays(-5) }
                }
            }
        };

        db.WorkRequests.AddRange(seedData);
        db.SaveChanges();
    }
}

app.Run();
