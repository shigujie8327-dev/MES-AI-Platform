import { CalendarDays, Clock3, Factory, RefreshCw } from 'lucide-react'
import type { DashboardFilters } from '../types/dashboard'

interface Props {
  filters: DashboardFilters | null
  lineId: string
  shiftCalendarId: string
  loading: boolean
  onLineChange: (value: string) => void
  onShiftChange: (value: string) => void
  onApply: () => void
}

export function TopFilterBar({
  filters, lineId, shiftCalendarId, loading, onLineChange, onShiftChange, onApply,
}: Props) {
  const shift = filters?.shifts.find((item) => item.shiftCalendarId === shiftCalendarId)
  const fieldClass = 'h-9 rounded-md border border-slate-300 bg-white px-3 text-sm font-medium text-slate-700 outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-100'

  return (
    <section className="dashboard-card flex flex-wrap items-end gap-3 rounded-lg p-3">
      <div className="mr-1 flex items-center gap-2 self-center border-r border-slate-200 pr-4">
        <div className="rounded-md bg-blue-50 p-2 text-blue-700"><Factory size={18} /></div>
        <div>
          <div className="text-[10px] font-bold uppercase tracking-[.15em] text-slate-400">Shopfloor</div>
          <div className="text-sm font-bold text-slate-800">Live overview</div>
        </div>
      </div>
      <label className="grid min-w-36 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        Range
        <select className={fieldClass} value="this-shift" disabled>
          <option value="this-shift">This Shift</option>
        </select>
      </label>
      <label className="grid gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        From
        <span className="relative">
          <CalendarDays className="absolute left-2.5 top-2.5 text-slate-400" size={15} />
          <input className={`${fieldClass} w-36 pl-8`} value={shift?.startDateTime.slice(0, 16).replace('T', ' ') ?? '--'} readOnly />
        </span>
      </label>
      <label className="grid gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        To
        <span className="relative">
          <Clock3 className="absolute left-2.5 top-2.5 text-slate-400" size={15} />
          <input className={`${fieldClass} w-36 pl-8`} value={shift?.endDateTime.slice(0, 16).replace('T', ' ') ?? '--'} readOnly />
        </span>
      </label>
      <label className="grid min-w-64 flex-1 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        Line
        <select className={fieldClass} value={lineId} onChange={(event) => onLineChange(event.target.value)}>
          {filters?.lines.map((line) => <option key={line.id} value={line.id}>{line.code} · {line.name}</option>)}
        </select>
      </label>
      <label className="grid min-w-44 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        Shift
        <select className={fieldClass} value={shiftCalendarId} onChange={(event) => onShiftChange(event.target.value)}>
          {filters?.shifts.map((item) => <option key={item.shiftCalendarId} value={item.shiftCalendarId}>{item.name} · {item.workDate}</option>)}
        </select>
      </label>
      <button onClick={onApply} disabled={loading} className="flex h-9 items-center gap-2 rounded-md bg-blue-700 px-4 text-sm font-bold text-white shadow-sm transition hover:bg-blue-800 disabled:opacity-60">
        <RefreshCw size={15} className={loading ? 'animate-spin' : ''} /> Apply
      </button>
    </section>
  )
}
