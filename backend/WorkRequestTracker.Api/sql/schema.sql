-- ================================================================
-- SQLite schema for the Work Request Tracker module.
--
-- Priority is stored as a string rather than an integer so that
-- raw SQL queries are self-documenting. The same applies to Status.
-- ================================================================

-- Main work requests table
CREATE TABLE WorkRequests (
    Id              TEXT PRIMARY KEY,                          -- GUID
    Title           TEXT    NOT NULL,                          -- Short summary
    ClientName      TEXT    NOT NULL,                          -- Requesting client
    Description     TEXT    NOT NULL,                          -- Detailed description
    Priority        TEXT    NOT NULL DEFAULT 'Medium',         -- Low | Medium | High
    Status          TEXT    NOT NULL DEFAULT 'New',            -- New | InProgress | Blocked | Completed
    DueDate         TEXT    NOT NULL,                          -- ISO 8601 date
    CreatedAt       TEXT    NOT NULL DEFAULT (datetime('now')),
    UpdatedAt       TEXT    NOT NULL DEFAULT (datetime('now'))
);

-- Notes are a separate table with a foreign key to WorkRequests.
-- CASCADE delete means removing a work request removes its notes.
CREATE TABLE Notes (
    Id              TEXT PRIMARY KEY,                          -- GUID
    WorkRequestId   TEXT    NOT NULL,                          -- FK -> WorkRequests.Id
    Content         TEXT    NOT NULL,                          -- Note body text
    CreatedAt       TEXT    NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (WorkRequestId) REFERENCES WorkRequests(Id) ON DELETE CASCADE
);

-- Index on Status: the list endpoint's most common filter is ?status=XYZ.
-- Without this index, every status-filtered query would scan the full table.
CREATE INDEX IX_WorkRequests_Status ON WorkRequests(Status);

-- Index on ClientName: the search parameter matches against both Title and
-- ClientName. A B-tree index on ClientName makes the LIKE/substring search
-- (via `Contains` in EF Core) significantly faster as the table grows.
CREATE INDEX IX_WorkRequests_ClientName ON WorkRequests(ClientName);
