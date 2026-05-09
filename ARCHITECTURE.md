# Architecture Note — Work Request Tracker

## Backend Structure

ASP.NET Core 8 Web API with EF Core + SQLite. The project is organised into four layers:

- **Models** — `WorkRequest` and `Note` entities with string-based enum properties (`Priority`, `WorkStatus`). Stored as strings in SQLite for raw-query readability over magic integers.
- **Controllers** — Single `WorkRequestsController` with five REST endpoints: list (paginated + filterable), get-by-id, create, patch-status, and add-note. Returns a uniform `ErrorResponse` envelope on all failures.
- **Dtos** — Immutable records for responses, annotated classes for requests with `[Required]` / `[RegularExpression]` validation.
- **Middleware** — Global error handler maps `KeyNotFoundException` → 404, `ArgumentException` → 400, everything else → 500.

The SQLite database is auto-created and seeded on startup if empty (5 sample records with varied statuses, priorities, and notes).

## Frontend Structure

Next.js 14 App Router with TypeScript and Tailwind CSS. Client components (`"use client"`) handle data fetching and interactivity:

- **`lib/api.ts`** — Typed fetch client. All calls go to `/api/*` which Next.js rewrites to the backend via `next.config.js`, avoiding CORS entirely.
- **`components/WorkRequestList.tsx`** — Main orchestrator: fetches list on mount, re-fetches on filter/search/page change, renders table with inline status dropdown and note button, handles loading/error/empty states.
- **`components/CreateRequestModal.tsx`** — Modal form with local state, calls `POST /api/work-requests`, displays server errors inline.
- **`components/StatusBadge.tsx`** — Pure presentational pill.

## Trade-offs Made (2-Hour Limit)

- **Single controller file** — Would split into query/service/repository layers in production.
- **No authentication/authorization** — No user context, no role-based status transitions.
- **No integration tests** — Only manual curl/PowerShell verification. No unit tests.
- **`prompt()` for notes** — The add-note UX uses a browser prompt dialog instead of a proper inline form.
- **Client-only data fetching** — No server-side rendering of the list (no `getServerSideProps` or RSC data fetching), so the first paint shows "Loading...".
- **No pagination on the frontend dropdown** — All 4 statuses shown; would be dynamic for real-world scale.
- **SQLite instead of SQL Server** — Zero-config for development; would swap to SQL Server + migrations in production.
- **Seed data in `Program.cs`** — Pragmatic for demo but should be a standalone seed script or migration.

## Production Improvements

- **Split backend into clean architecture** — Controllers → Application Services → Repository pattern → EF Core. Add `MediatR` for CQRS if the domain grows.
- **Add authentication** — ASP.NET Core Identity + JWT bearer tokens. Status transitions and note creation should capture the acting user.
- **Audit log** — Track who changed what status and when.
- **File attachments** — Allow uploading files to work requests (Azure Blob / S3).
- **Real-time updates** — SignalR hub so multiple users see changes without polling.
- **Add proper pagination controls** — Page size selector, "go to page" input.
- **Replace `prompt()`** with a proper inline note-input component.
- **Server-side rendering** — Fetch data in a React Server Component or `getServerSideProps` for instant first paint and SEO.
- **Full test suite** — Backend integration tests with `WebApplicationFactory`, frontend component tests with `vitest` + `testing-library`.

## Demo Sequence

1. Open `http://localhost:3000` — see the pre-seeded 5 work requests in a table.
2. Filter by "InProgress" via the dropdown — table updates to 1 row.
3. Type "Acme" in search — narrows to 2 rows.
4. Click "+ New Request" — fill form, submit, new row appears.
5. Change a status dropdown from "New" to "InProgress" — PATCH call updates it immediately.
6. Click "+Note" on a row — prompt for text, note is posted.

## Remaining Risks & Assumptions

- **Background processes** — The dev servers (`dotnet run`, `next dev`) are launched as detached processes. They will not survive a system restart. VS Code integrated terminals are the intended runtime approach.
- **SQLite file** — `work_requests.db` lives in the backend project root. It is not gitignored (should be). Concurrent writes from multiple API instances are unsafe — SQLite is single-writer.
- **No HTTPS enforcement** — The frontend calls the backend over HTTP via the proxy. In production, both should terminate TLS at the load balancer/reverse proxy.
- **Seed data timestamps** — Hardcoded relative to UTC now at startup. Dates will become stale if the app runs for weeks without a reseed.
- **CORS removed** — The proxy eliminated the need for CORS, but if the frontend and backend are ever deployed to different origins, CORS must be re-enabled with strict origin validation.
