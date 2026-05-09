// Lightweight fetch-based API client.
// Every method returns a typed promise; the shared request() helper
// handles JSON serialisation and non-OK responses uniformly.

import { WorkRequest, WorkRequestListResponse, CreateWorkRequestPayload } from "./types"

// Default to localhost:5062 (ASP.NET dev URL). Override via env var.
// Uses relative URLs — Next.js rewrites proxy /api/* to the backend.
// Override with NEXT_PUBLIC_API_URL for a different backend host.
const BASE_URL = process.env.NEXT_PUBLIC_API_URL || "/api"

/**
 * Generic fetch wrapper.
 * - Sets Content-Type to application/json.
 * - Parses JSON on success.
 * - Throws with the server's error title on non-OK responses.
 */
async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${url}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  })

  if (!res.ok) {
    // Try to extract the structured error; fall back to a generic message
    const error = await res.json().catch(() => ({ title: "Request failed" }))
    throw new Error(error.title || `HTTP ${res.status}`)
  }

  return res.json()
}

/** Typed API surface matching every backend endpoint. */
export const api = {
  /** GET /api/work-requests?status=&search=&page=&pageSize= */
  list(params: {
    status?: string
    search?: string
    page?: number
    pageSize?: number
  }): Promise<WorkRequestListResponse> {
    const qs = new URLSearchParams()
    if (params.status) qs.set("status", params.status)
    if (params.search) qs.set("search", params.search)
    if (params.page) qs.set("page", String(params.page))
    if (params.pageSize) qs.set("pageSize", String(params.pageSize))
    return request(`/work-requests?${qs}`)
  },

  /** GET /api/work-requests/{id} */
  getById(id: string): Promise<WorkRequest> {
    return request(`/work-requests/${id}`)
  },

  /** POST /api/work-requests */
  create(payload: CreateWorkRequestPayload): Promise<WorkRequest> {
    return request("/work-requests", {
      method: "POST",
      body: JSON.stringify(payload),
    })
  },

  /** PATCH /api/work-requests/{id}/status */
  updateStatus(id: string, status: string): Promise<WorkRequest> {
    return request(`/work-requests/${id}/status`, {
      method: "PATCH",
      body: JSON.stringify({ status }),
    })
  },

  /** POST /api/work-requests/{id}/notes */
  addNote(id: string, content: string): Promise<WorkRequest> {
    return request(`/work-requests/${id}/notes`, {
      method: "POST",
      body: JSON.stringify({ content }),
    })
  },
}
