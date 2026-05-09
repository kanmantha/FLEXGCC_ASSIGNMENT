// Root layout for the Next.js app.
// Sets the page title and applies a light grey background globally.

import type { Metadata } from "next"
import "./globals.css"

export const metadata: Metadata = {
  title: "Work Request Tracker",
}

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      {/* antialiased gives smoother font rendering on modern screens */}
      <body className="bg-gray-50 text-gray-900 antialiased">{children}</body>
    </html>
  )
}
