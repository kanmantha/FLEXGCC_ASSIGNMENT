// Home page — the single-page entry point for the Work Request Tracker.
// Renders a centred main wrapper containing the list component.

import { WorkRequestList } from "../components/WorkRequestList"

export default function Home() {
  return (
    <main className="max-w-6xl mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold mb-6">Work Requests</h1>
      <WorkRequestList />
    </main>
  )
}
