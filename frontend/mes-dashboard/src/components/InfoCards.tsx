import { Boxes, CalendarClock, Hash, Layers3 } from 'lucide-react'
import type { LineOverview } from '../types/dashboard'

export function InfoCards({ data }: { data: LineOverview }) {
  const cards = [
    { label: 'Material Number', value: data.materialNumber, sub: data.materialDescription, icon: Hash, color: 'text-blue-700 bg-blue-50' },
    { label: 'Production Version', value: data.productionVersion, sub: `Run ${data.productionRunId.slice(0, 8)}`, icon: Layers3, color: 'text-indigo-700 bg-indigo-50' },
    { label: 'Start Time', value: data.startTime.slice(11, 16), sub: data.workDate, icon: CalendarClock, color: 'text-cyan-700 bg-cyan-50' },
    { label: 'Production', value: `${data.oee.totalQty.toLocaleString()} / ${data.oee.targetQty.toLocaleString()}`, sub: `${data.oee.goodQty.toLocaleString()} good · ${data.oee.scrapQty.toLocaleString()} scrap`, icon: Boxes, color: 'text-emerald-700 bg-emerald-50' },
  ]

  return (
    <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
      {cards.map(({ label, value, sub, icon: Icon, color }) => (
        <article key={label} className="dashboard-card flex min-h-24 items-center gap-3 rounded-lg p-4">
          <div className={`rounded-lg p-2.5 ${color}`}><Icon size={20} /></div>
          <div className="min-w-0">
            <p className="text-[10px] font-bold uppercase tracking-[.13em] text-slate-400">{label}</p>
            <p className="mt-1 truncate text-xl font-extrabold tracking-tight text-slate-800">{value}</p>
            <p className="mt-0.5 truncate text-xs text-slate-500">{sub}</p>
          </div>
        </article>
      ))}
    </section>
  )
}
