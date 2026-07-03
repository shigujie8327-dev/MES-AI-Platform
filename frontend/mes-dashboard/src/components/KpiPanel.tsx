import { ArrowUpRight, BarChart3 } from 'lucide-react'
import type { LineKpi } from '../types/dashboard'
import { formatMinutes, formatPercent, formatQuantity } from '../utils/formatters'
import { useI18n } from '../i18n'

export function KpiPanel({ kpi }: { kpi: LineKpi }) {
  const { t } = useI18n()
  const rows = [
    [t('productivity'), formatQuantity(kpi.productivity), t('current'), 'text-blue-700'],
    ['FTTQ', formatPercent(kpi.fttq), t('firstTimeQuality'), 'text-emerald-700'],
    [t('lastShiftQty'), formatQuantity(kpi.lastShiftQty), t('pieces'), 'text-slate-800'],
    [t('avgLotSize'), formatQuantity(kpi.avgLotSizeWeek), t('thisWeek'), 'text-slate-800'],
    [t('lastChangeover'), formatMinutes(kpi.lastChangeoverMinutes), t('latest'), 'text-amber-700'],
    [t('avgChangeover'), formatMinutes(kpi.avgChangeoverMinutesWeek), t('thisWeek'), 'text-violet-700'],
  ]
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center gap-2 border-b border-slate-100 pb-3"><BarChart3 size={17} className="text-blue-700" /><h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">{t('lineKpi')}</h2></header>
      <div className="mt-2 divide-y divide-slate-100">
        {rows.map(([label, value, detail, tone]) => (
          <div key={label} className="flex items-center justify-between rounded-lg px-2 py-2.5 transition hover:bg-slate-50">
            <div><p className="text-xs font-semibold text-slate-600">{label}</p><p className="text-[10px] text-slate-400">{detail}</p></div>
            <div className={`flex items-center gap-1 text-lg font-black ${tone}`}>{value}{label === t('productivity') && <ArrowUpRight size={14} />}</div>
          </div>
        ))}
      </div>
    </section>
  )
}
