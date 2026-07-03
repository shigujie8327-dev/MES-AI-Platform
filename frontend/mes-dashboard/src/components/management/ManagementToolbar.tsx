import type { ReactNode } from 'react'

export function ManagementToolbar({ children }: { children: ReactNode }) {
  return <div className="flex gap-1.5 overflow-x-auto border-b border-slate-200 bg-white px-4 py-2.5">{children}</div>
}
