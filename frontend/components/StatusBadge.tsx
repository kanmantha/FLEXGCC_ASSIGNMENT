// Small presentational component that renders a coloured pill
// representing the current status of a work request.

/** Maps each status to a Tailwind colour scheme. */
const colors: Record<string, string> = {
  New: "bg-blue-100 text-blue-800",
  InProgress: "bg-yellow-100 text-yellow-800",
  Blocked: "bg-red-100 text-red-800",
  Completed: "bg-green-100 text-green-800",
}

export function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
        colors[status] || "bg-gray-100 text-gray-800"
      }`}
    >
      {status}
    </span>
  )
}
