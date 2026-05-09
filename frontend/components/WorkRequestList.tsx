"use client"

// Main list component for the Work Request Tracker.
// Responsibilities:
//   - Fetch paginated list from the API (re-fetches on filter/search/page change)
//   - Render a table with inline status updates and note-adding
//   - Show loading/error/empty states
//   - Host the CreateRequestModal

import { useEffect, useState, useCallback } from "react"
import { api } from "../lib/api"
import { WorkRequest } from "../lib/types"
import { StatusBadge } from "./StatusBadge"
import { CreateRequestModal } from "./CreateRequestModal"

/** Dropdown options for the status filter. */
const STATUS_OPTIONS = ["", "New", "InProgress", "Blocked", "Completed"] as const

export function WorkRequestList() {
  // --- State ---
  const [items, setItems] = useState<WorkRequest[]>([])
  const [total, setTotal] = useState(0)
  const [status, setStatus] = useState("")       // Active status filter
  const [search, setSearch] = useState("")        // Search input value
  const [page, setPage] = useState(1)             // Current page (1-based)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState("")
  const [showCreate, setShowCreate] = useState(false)
  const pageSize = 20

  // --- Fetching ---
  // Memoised so useEffect doesn't re-run on every render;
  // only re-fetches when status, search, or page changes.
  const fetchList = useCallback(async () => {
    setLoading(true)
    setError("")
    try {
      const data = await api.list({
        status: status || undefined,
        search: search || undefined,
        page,
        pageSize,
      })
      setItems(data.items)
      setTotal(data.total)
    } catch (err: any) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }, [status, search, page])

  useEffect(() => {
    fetchList()
  }, [fetchList])

  // --- Actions ---

  /** Update the status of a work request via PATCH, then refresh. */
  async function handleStatusUpdate(id: string, newStatus: string) {
    try {
      await api.updateStatus(id, newStatus)
      fetchList()
    } catch (err: any) {
      alert(err.message)
    }
  }

  /** Prompt for note text, send it via POST, then refresh. */
  async function handleAddNote(id: string) {
    const content = prompt("Add a note:")
    if (!content) return
    try {
      await api.addNote(id, content)
      fetchList()
    } catch (err: any) {
      alert(err.message)
    }
  }

  const totalPages = Math.ceil(total / pageSize)

  // --- Render ---
  return (
    <div className="space-y-4">
      {/* Toolbar: filter, search, create button */}
      <div className="flex flex-wrap items-center gap-3">
        <select
          className="rounded-md border border-gray-300 px-3 py-2 text-sm"
          value={status}
          onChange={(e) => { setStatus(e.target.value); setPage(1) }}
        >
          <option value="">All Statuses</option>
          {STATUS_OPTIONS.filter(Boolean).map((s) => (
            <option key={s} value={s}>{s}</option>
          ))}
        </select>

        <input
          placeholder="Search by title or client..."
          className="rounded-md border border-gray-300 px-3 py-2 text-sm flex-1 min-w-[200px]"
          value={search}
          onChange={(e) => { setSearch(e.target.value); setPage(1) }}
        />

        <button
          onClick={() => setShowCreate(true)}
          className="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-md hover:bg-blue-700"
        >
          + New Request
        </button>
      </div>

      {/* Error banner */}
      {error && (
        <div className="text-sm text-red-600 bg-red-50 rounded-md px-4 py-3">{error}</div>
      )}

      {/* Loading indicator */}
      {loading && <div className="text-gray-500 text-sm">Loading...</div>}

      {/* Data table (only when not loading and no error) */}
      {!loading && !error && (
        <>
          <div className="overflow-x-auto rounded-lg border border-gray-200">
            <table className="min-w-full divide-y divide-gray-200 text-sm">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Title</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Client</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Priority</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Status</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Due</th>
                  <th className="px-4 py-3 text-left font-medium text-gray-500">Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-200">
                {/* Empty state */}
                {items.length === 0 && (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-gray-400">
                      No work requests found
                    </td>
                  </tr>
                )}
                {/* Data rows */}
                {items.map((wr) => (
                  <tr key={wr.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-medium">{wr.title}</td>
                    <td className="px-4 py-3">{wr.clientName}</td>
                    {/* Priority with semantic colouring */}
                    <td className="px-4 py-3">
                      <span className={`text-xs font-semibold ${
                        wr.priority === "High" ? "text-red-600" :
                        wr.priority === "Medium" ? "text-yellow-600" :
                        "text-gray-600"
                      }`}>
                        {wr.priority}
                      </span>
                    </td>
                    <td className="px-4 py-3"><StatusBadge status={wr.status} /></td>
                    <td className="px-4 py-3">{new Date(wr.dueDate).toLocaleDateString()}</td>
                    {/* Inline actions: status dropdown + add-note button */}
                    <td className="px-4 py-3">
                      <div className="flex gap-2">
                        <select
                          className="rounded border border-gray-300 px-2 py-1 text-xs"
                          value={wr.status}
                          onChange={(e) => handleStatusUpdate(wr.id, e.target.value)}
                        >
                          <option value="New">New</option>
                          <option value="InProgress">InProgress</option>
                          <option value="Blocked">Blocked</option>
                          <option value="Completed">Completed</option>
                        </select>
                        <button
                          onClick={() => handleAddNote(wr.id)}
                          className="text-xs text-blue-600 hover:underline"
                        >
                          +Note
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* Pagination controls — only show when there are multiple pages */}
          {totalPages > 1 && (
            <div className="flex justify-between items-center text-sm text-gray-500">
              <span>{total} total</span>
              <div className="flex gap-2">
                <button
                  disabled={page <= 1}
                  onClick={() => setPage((p) => p - 1)}
                  className="px-3 py-1 rounded border disabled:opacity-40 hover:bg-gray-100"
                >
                  Prev
                </button>
                <span className="px-3 py-1">Page {page} of {totalPages}</span>
                <button
                  disabled={page >= totalPages}
                  onClick={() => setPage((p) => p + 1)}
                  className="px-3 py-1 rounded border disabled:opacity-40 hover:bg-gray-100"
                >
                  Next
                </button>
              </div>
            </div>
          )}
        </>
      )}

      {/* Create modal */}
      {showCreate && (
        <CreateRequestModal
          onClose={() => setShowCreate(false)}
          onCreated={() => { setShowCreate(false); fetchList() }}
        />
      )}
    </div>
  )
}
