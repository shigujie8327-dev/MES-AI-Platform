import { CalendarDays, Clock3, Factory, RefreshCw } from 'lucide-react'
import type { DashboardFilters } from '../types/dashboard'
import { useI18n } from '../i18n'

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
  const { t, translateValue } = useI18n()
  const shift = filters?.shifts.find((item) => item.shiftCalendarId === shiftCalendarId)
  const fieldClass = 'h-10 rounded-lg border border-slate-200 bg-slate-50/80 px-3 text-sm font-semibold text-slate-700 outline-none transition hover:border-blue-300 hover:bg-white focus:border-blue-500 focus:bg-white focus:ring-3 focus:ring-blue-100'

  return (
    <section className="dashboard-card flex flex-wrap items-end gap-3 rounded-xl border-t-2 border-t-blue-500 p-3.5">
      <div className="mr-1 flex items-center gap-2 self-center border-r border-slate-200 pr-4">
        <div className="rounded-lg bg-gradient-to-br from-blue-600 to-blue-800 p-2.5 text-white shadow-sm"><Factory size={18} /></div>
        <div>
          <div className="text-[10px] font-bold uppercase tracking-[.15em] text-slate-400">{t('shopfloor')}</div>
          <div className="text-sm font-bold text-slate-800">{t('liveOverview')}</div>
        </div>
      </div>
      <label className="grid min-w-36 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        {t('range')}
        <select className={fieldClass} value="this-shift" disabled>
          <option value="this-shift">{t('thisShift')}</option>
        </select>
      </label>
      <label className="grid gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        {t('from')}
        <span className="relative">
          <CalendarDays className="absolute left-2.5 top-2.5 text-slate-400" size={15} />
          <input className={`${fieldClass} w-36 pl-8`} value={shift?.startDateTime.slice(0, 16).replace('T', ' ') ?? '--'} readOnly />
        </span>
      </label>
      <label className="grid gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        {t('to')}
        <span className="relative">
          <Clock3 className="absolute left-2.5 top-2.5 text-slate-400" size={15} />
          <input className={`${fieldClass} w-36 pl-8`} value={shift?.endDateTime.slice(0, 16).replace('T', ' ') ?? '--'} readOnly />
        </span>
      </label>
      <label className="grid min-w-64 flex-1 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        {t('line')}
        <select className={fieldClass} value={lineId} onChange={(event) => onLineChange(event.target.value)}>
          {filters?.lines.map((line) => <option key={line.id} value={line.id}>{line.code} · {line.name}</option>)}
        </select>
      </label>
      <label className="grid min-w-44 gap-1 text-[10px] font-bold uppercase tracking-wider text-slate-500">
        {t('shift')}
        <select className={fieldClass} value={shiftCalendarId} onChange={(event) => onShiftChange(event.target.value)}>
          {filters?.shifts.map((item) => <option key={item.shiftCalendarId} value={item.shiftCalendarId}>{translateValue(item.name)} · {item.workDate}</option>)}
        </select>
      </label>
      <button onClick={onApply} disabled={loading} className="flex h-10 items-center gap-2 rounded-lg bg-gradient-to-r from-blue-700 to-blue-600 px-5 text-sm font-bold text-white shadow-[0_4px_12px_rgba(29,78,216,.24)] transition hover:-translate-y-0.5 hover:shadow-[0_6px_16px_rgba(29,78,216,.3)] disabled:translate-y-0 disabled:opacity-60">
        <RefreshCw size={15} className={loading ? 'animate-spin' : ''} /> {t('apply')}
      </button>
    </section>
  )
}
