# Acceptance Criteria — Work Request Tracker

1. **User can see a paginated list of work requests.**
   Given the API returns multiple work requests, the list page displays them in a table with columns: Title, Client, Priority, Status, Due, Actions. If more than 20 exist, pagination controls appear.

2. **User can filter work requests by status.**
   Selecting a status from the filter dropdown (New, InProgress, Blocked, Completed) re-fetches the list and shows only matching requests. Selecting "All Statuses" returns all.

3. **User can search by title or client name.**
   Typing in the search input re-fetches the list and shows only requests whose Title or ClientName contains the search string (case-insensitive, substring match).

4. **User cannot create a request without title, client name, description, priority, and due date.**
   Submitting the create form with any required field empty results in a 400 response. The backend returns a `ValidationError` envelope listing each missing field. The frontend displays the error message.

5. **User can create a new work request with valid fields.**
   Filling all required fields and submitting returns a 201 response. The new request appears in the list immediately after creation (the modal closes and the list refreshes).

6. **User can update the status of a work request.**
   Changing the status dropdown on any row (e.g. from "New" to "InProgress") sends a PATCH request. The table row updates to reflect the new status badge without a full page reload.

7. **User can add a note to a work request.**
   Clicking "+Note" on a row, entering text in the prompt, and confirming sends a POST request. The list refreshes; the note is persisted and returned with the work request. Submitting an empty string or cancelling the prompt does nothing.

8. **System returns a consistent error response for unexpected scenarios.**
   Requesting a non-existent work request by ID returns a 404 with `{ type: "NotFound", title: "...", status: 404 }`. An unhandled server error returns 500 with `{ type: "InternalServerError", ... }`.
