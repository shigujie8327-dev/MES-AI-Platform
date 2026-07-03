import { TimerOff } from 'lucide-react'
import type { DowntimeEvent } from '../types/dashboard'
import { useI18n } from '../i18n'

export function DowntimeGantt({ data }: { data: DowntimeEvent[] }) {
  const { t, translateValue } = useI18n()
  const dayStart = 7 * 60
  const totalMinutes = 12 * 60
  const minuteOfDay = (iso: string) => { const date = new Date(iso); return date.getUTCHours() * 60 + date.getUTCMinutes() }
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center justify-between"><div className="flex items-center gap-2"><TimerOff size={17} className="text-blue-700" /><h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">{t('downtimeTimeline')}</h2></div><div className="flex gap-3 text-[10px] font-semibold text-slate-500"><span><i className="mr-1 inline-block h-2 w-2 rounded-full bg-amber-400" />{t('planned')}</span><span><i className="mr-1 inline-block h-2 w-2 rounded-full bg-rose-500" />{t('unplanned')}</span></div></header>
      <div className="mt-5 flex justify-between border-b border-slate-200 pb-2 text-[9px] font-semibold text-slate-400">{['07:00','09:00','11:00','13:00','15:00','17:00','19:00'].map((time) => <span key={time}>{time}</span>)}</div>
      <div className="relative mt-4 min-h-36 overflow-hidden rounded-lg border border-slate-200 bg-gradient-to-b from-slate-50 to-white p-3">
        <div className="absolute inset-0 grid grid-cols-6 divide-x divide-slate-200/70">{Array.from({ length: 6 }).map((_, i) => <div key={i} />)}</div>
        {data.map((item, index) => {
          const left = Math.max(0, ((minuteOfDay(item.startTime) - dayStart) / totalMinutes) * 100)
          const width = Math.max(2.5, (item.durationMinutes / totalMinutes) * 100)
          return <div key={item.id} className="relative mb-2 h-8" title={`${translateValue(item.reasonName)} · ${item.durationMinutes} min`}><div className={`absolute top-0 flex h-7 min-w-20 items-center overflow-hidden rounded px-2 text-[10px] font-bold text-white shadow-sm ${item.isPlanned ? 'bg-amber-500' : 'bg-rose-500'}`} style={{ left: `${left}%`, width: `${width}%`, top: `${index * 2}px` }}><span className="truncate">{item.startLabel} · {translateValue(item.reasonName)}</span></div></div>
        })}
        {data.length === 0 && <div className="relative flex h-24 items-center justify-center text-sm text-slate-400">{t('noDowntime')}</div>}
      </div>
      <div className="mt-3 flex flex-wrap gap-x-4 gap-y-1 text-[10px] text-slate-500">{data.map((item) => <span key={item.id}><strong className="text-slate-700">{item.startLabel}–{item.endLabel}</strong> {translateValue(item.reasonName)} ({item.durationMinutes}m)</span>)}</div>
    </section>
  )
}
