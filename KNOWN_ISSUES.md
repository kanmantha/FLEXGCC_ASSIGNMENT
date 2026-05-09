# Known Issues / Not Done

1. **Authentication & authorization are not implemented.** Any user can create, update, or add notes without login. No role-based guard on status transitions.

2. **Status transition rules are not enforced.** The API allows arbitrary jumps (e.g. New → Completed skipping InProgress). A real workflow would restrict valid transitions (e.g. only InProgress → Completed, never New → Completed).

3. **Add-note UX uses `prompt()`.** A browser dialog is used instead of a proper inline form or modal. This works but feels unfinished — no multi-line input, no character count, no edit/delete.

4. **No audit trail.** Status changes and note additions are not attributed to a user. There is no history log showing who did what and when.

5. **Loading state shows "Loading..." text instead of a skeleton or spinner.** The UX is functional but minimal.

6. **No error toast or persistent notification.** Errors surface as a banner above the table (list) or inline text (modal). There is no global toast system.

7. **Seed data timestamps are relative to startup time.** They will become increasingly stale if the app runs for days without a fresh database.

8. **SQLite file is not gitignored.** `work_requests.db` and `work_requests.db-shm` / `-wal` could be accidentally committed.

9. **No HTTPS in frontend-to-backend communication.** The Next.js proxy forwards over HTTP. Production would enforce TLS end-to-end.

10. **No tests.** No backend integration tests, no frontend component tests, no end-to-end tests.
