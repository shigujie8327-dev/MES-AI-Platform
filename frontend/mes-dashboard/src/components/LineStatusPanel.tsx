import { AlertTriangle, Gauge, Users, Wrench } from 'lucide-react'
import type { LineStatus } from '../types/dashboard'
import { useI18n } from '../i18n'

export function LineStatusPanel({ status }: { status: LineStatus }) {
  const { t, translateValue } = useI18n()
  const stats = [
    { label: t('cycleTime'), value: `${status.cycleTimeActualSeconds}s`, sub: `${t('target')} ${status.cycleTimeTargetSeconds}s`, icon: Gauge, tone: status.cycleTimeActualSeconds <= status.cycleTimeTargetSeconds ? 'text-emerald-600' : 'text-amber-600' },
    { label: t('manPower'), value: status.manPowerActual, sub: `${t('target')} ${status.manPowerTarget}`, icon: Users, tone: 'text-blue-600' },
    { label: t('issues'), value: status.issuesCount, sub: `${status.exceptionsCount} ${t('exceptions')}`, icon: AlertTriangle, tone: 'text-amber-600' },
    { label: t('maintenance'), value: status.maintenanceRequestCount, sub: t('openRequests'), icon: Wrench, tone: 'text-violet-600' },
  ]
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center justify-between border-b border-slate-100 pb-3">
        <h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">{t('lineStatus')}</h2>
        <span className="flex items-center gap-1.5 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-bold text-emerald-700"><span className="h-2 w-2 animate-pulse rounded-full bg-emerald-500" />{translateValue(status.status)}</span>
      </header>
      <div className="my-4 rounded-xl bg-gradient-to-br from-blue-600 via-blue-700 to-blue-950 px-5 py-4 text-white shadow-[0_8px_20px_rgba(30,64,175,.18)]">
        <p className="text-[10px] font-bold uppercase tracking-[.16em] text-blue-200">{t('currentStateDuration')}</p>
        <div className="mt-1 flex items-end justify-between"><span className="text-3xl font-black">{status.statusDurationMinutes}<small className="ml-1 text-sm font-semibold text-blue-200">min</small></span><span className="text-xs text-blue-100">{t('updated')} {new Date(status.snapshotTime).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</span></div>
      </div>
      <div className="grid grid-cols-2 gap-3">
        {stats.map(({ label, value, sub, icon: Icon, tone }) => (
          <div key={label} className="rounded-lg border border-slate-100 bg-slate-50/80 p-3 transition hover:border-blue-100 hover:bg-blue-50/40">
            <div className="flex items-center justify-between"><p className="text-[10px] font-bold uppercase tracking-wider text-slate-400">{label}</p><Icon size={16} className={tone} /></div>
            <p className="mt-1 text-xl font-black text-slate-800">{value}</p><p className="text-[11px] text-slate-500">{sub}</p>
          </div>
        ))}
      </div>
    </section>
  )
}
