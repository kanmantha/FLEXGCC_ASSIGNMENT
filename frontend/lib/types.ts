// TypeScript type definitions mirroring the backend DTOs.
// Using union literals for status and priority ensures type safety
// when switching on these values in components.

/** Mirrors the server-side WorkRequestDto. */
export interface WorkRequest {
  id: string
  title: string
  clientName: string
  description: string
  priority: "Low" | "Medium" | "High"
  status: "New" | "InProgress" | "Blocked" | "Completed"
  dueDate: string
  createdAt: string
  updatedAt: string
  notes: Note[]
}

/** Mirrors the server-side NoteDto. */
export interface Note {
  id: string
  content: string
  createdAt: string
}

/** Shape returned by the paginated GET /api/work-requests endpoint. */
export interface WorkRequestListResponse {
  items: WorkRequest[]
  total: number
  page: number
  pageSize: number
}

/** Payload sent to POST /api/work-requests. */
export interface CreateWorkRequestPayload {
  title: string
  clientName: string
  description: string
  priority: string
  dueDate: string
}
