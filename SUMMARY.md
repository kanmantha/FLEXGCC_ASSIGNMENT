# Implementation Summary — Work Request Tracker

## Project Structure

```
G:\FLEXGCC_ASSIGNMENT\
├── backend\WorkRequestTracker.Api\
│   ├── Program.cs                        # Entry point, DI, SQLite, CORS, Swagger, seed data
│   ├── WorkRequestTracker.Api.csproj     # .NET 8, EF Core SQLite, Swashbuckle
│   ├── Models\
│   │   ├── Enums.cs                      # Priority (Low/Medium/High), WorkStatus (New/InProgress/Blocked/Completed)
│   │   └── WorkRequest.cs               # WorkRequest + Note entities
│   ├── Dtos\
│   │   ├── WorkRequestDto.cs            # Response DTO
│   │   ├── CreateWorkRequestDto.cs      # POST body with [Required] validation
│   │   ├── UpdateStatusDto.cs           # PATCH body with [RegularExpression] validation
│   │   ├── AddNoteDto.cs                # POST /notes body
│   │   └── ErrorResponse.cs             # Uniform error envelope
│   ├── Data\AppDbContext.cs             # EF Core context, config, indexes on Status & ClientName
│   ├── Controllers\WorkRequestsController.cs  # 5 REST endpoints
│   ├── Middleware\ErrorHandlingMiddleware.cs   # 404/400/500 → ErrorResponse
│   ├── Properties\launchSettings.json   # Ports 56733 (HTTPS) and 56734 (HTTP)
│   └── sql\schema.sql                   # DDL with indexes and foreign key
├── frontend\
│   ├── next.config.js                   # Rewrite proxy: /api/* → backend
│   ├── app\page.tsx                     # Home page
│   ├── app\layout.tsx                   # Root layout with metadata
│   ├── app\globals.css                  # Tailwind directives
│   ├── components\
│   │   ├── WorkRequestList.tsx          # List, filter, search, status update, note add
│   │   ├── CreateRequestModal.tsx       # Create form modal
│   │   └── StatusBadge.tsx              # Coloured status pill
│   └── lib\
│       ├── types.ts                     # TypeScript interfaces
│       └── api.ts                       # Typed fetch client, relative URLs
├── ARCHITECTURE.md
├── ACCEPTANCE.md
├── KNOWN_ISSUES.md
└── SUMMARY.md
```

## Backend API Endpoints

| Method | Path | Description |
|---|---|---|
| GET | `/api/work-requests?status=&search=&page=&pageSize=` | Paginated list with filters |
| GET | `/api/work-requests/{id}` | Single work request |
| POST | `/api/work-requests` | Create new request |
| PATCH | `/api/work-requests/{id}/status` | Transition status |
| POST | `/api/work-requests/{id}/notes` | Append a note |

All endpoints return `ErrorResponse { type, title, status, errors? }` on failure.

## Key Design Decisions

| Decision | Justification |
|---|---|
| **String enums in DB** | Readable in raw SQL, no magic number mapping |
| **SQLite** | Zero-config local dev; swap connection string for SQL Server in production |
| **Next.js proxy rewrites** | Eliminates CORS entirely — frontend calls `/api/*`, Next.js forwards to `:56734` |
| **Seed data in Program.cs** | Demo convenience; checks `!db.WorkRequests.Any()` to avoid duplicates |
| **Validation via DataAnnotations** | Server-side `[Required]` + `[RegularExpression]` catches bad input before business logic |
| **Client component data fetching** | Quick to implement; production would use React Server Components for instant first paint |

## How to Run

```bash
# Terminal 1 — Backend
cd backend\WorkRequestTracker.Api
dotnet run

# Terminal 2 — Frontend
cd frontend
npm run dev
```

- App: `http://localhost:3000`
- Swagger: `https://localhost:56733/swagger`

The database is auto-seeded with 5 sample work requests on first startup.
