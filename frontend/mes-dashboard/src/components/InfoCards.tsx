import { Boxes, CalendarClock, Hash, Layers3 } from 'lucide-react'
import type { LineOverview } from '../types/dashboard'
import { formatQuantity, formatTime } from '../utils/formatters'
import { useI18n } from '../i18n'

export function InfoCards({ data }: { data: LineOverview }) {
  const { t } = useI18n()
  const cards = [
    { label: t('materialNumber'), value: data.materialNumber, sub: data.materialDescription, icon: Hash, color: 'text-blue-700 bg-blue-50', accent: 'from-blue-600 to-cyan-400' },
    { label: t('productionVersion'), value: data.productionVersion, sub: `${t('run')} ${data.productionRunId.slice(0, 8)}`, icon: Layers3, color: 'text-indigo-700 bg-indigo-50', accent: 'from-indigo-600 to-violet-400' },
    { label: t('startTime'), value: formatTime(data.startTime), sub: data.workDate, icon: CalendarClock, color: 'text-cyan-700 bg-cyan-50', accent: 'from-cyan-600 to-sky-400' },
    { label: t('production'), value: `${formatQuantity(data.oee.totalQty)} / ${formatQuantity(data.oee.targetQty)}`, sub: `${formatQuantity(data.oee.goodQty)} ${t('good')} · ${formatQuantity(data.oee.scrapQty)} ${t('scrap')}`, icon: Boxes, color: 'text-emerald-700 bg-emerald-50', accent: 'from-emerald-600 to-teal-400' },
  ]

  return (
    <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
      {cards.map(({ label, value, sub, icon: Icon, color, accent }) => (
        <article key={label} className="dashboard-card group relative flex min-h-24 items-center gap-3 overflow-hidden rounded-xl p-4">
          <span className={`absolute inset-x-0 top-0 h-0.5 bg-gradient-to-r ${accent}`} />
          <div className={`rounded-xl p-2.5 transition group-hover:scale-105 ${color}`}><Icon size={20} /></div>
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
