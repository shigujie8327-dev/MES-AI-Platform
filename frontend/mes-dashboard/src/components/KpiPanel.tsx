import { ArrowUpRight, BarChart3 } from 'lucide-react'
import type { LineKpi } from '../types/dashboard'
import { formatMinutes, formatPercent, formatQuantity } from '../utils/formatters'

export function KpiPanel({ kpi }: { kpi: LineKpi }) {
  const rows = [
    ['Productivity', formatPercent(kpi.productivity), 'vs target', 'text-blue-700'],
    ['FTTQ', formatPercent(kpi.fttq), 'first time quality', 'text-emerald-700'],
    ['Last Shift Qty', formatQuantity(kpi.lastShiftQty), 'pieces', 'text-slate-800'],
    ['Avg Lot Size', formatQuantity(kpi.avgLotSizeWeek), 'this week', 'text-slate-800'],
    ['Last Changeover', formatMinutes(kpi.lastChangeoverMinutes), 'latest', 'text-amber-700'],
    ['Avg Changeover', formatMinutes(kpi.avgChangeoverMinutesWeek), 'this week', 'text-violet-700'],
  ]
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center gap-2 border-b border-slate-100 pb-3"><BarChart3 size={17} className="text-blue-700" /><h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">Line KPI</h2></header>
      <div className="mt-2 divide-y divide-slate-100">
        {rows.map(([label, value, detail, tone]) => (
          <div key={label} className="flex items-center justify-between rounded-lg px-2 py-2.5 transition hover:bg-slate-50">
            <div><p className="text-xs font-semibold text-slate-600">{label}</p><p className="text-[10px] text-slate-400">{detail}</p></div>
            <div className={`flex items-center gap-1 text-lg font-black ${tone}`}>{value}{label === 'Productivity' && <ArrowUpRight size={14} />}</div>
          </div>
        ))}
      </div>
    </section>
  )
}
