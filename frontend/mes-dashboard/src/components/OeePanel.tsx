import { Activity } from 'lucide-react'
import type { OeeOverview } from '../types/dashboard'
import { OeeGaugeCard } from './OeeGaugeCard'
import { useI18n } from '../i18n'

export function OeePanel({ oee }: { oee: OeeOverview }) {
  const { t } = useI18n()
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center justify-between border-b border-slate-100 pb-3">
        <div className="flex items-center gap-2"><Activity size={17} className="text-blue-700" /><h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">{t('oeePerformance')}</h2></div>
        <span className="flex items-center gap-1.5 rounded-full border border-emerald-100 bg-emerald-50 px-2.5 py-1 text-[10px] font-bold uppercase text-emerald-700"><i className="h-1.5 w-1.5 rounded-full bg-emerald-500" />{t('live')}</span>
      </header>
      <div className="grid grid-cols-2 items-end gap-1 sm:grid-cols-4">
        <div className="col-span-2 sm:col-span-1"><OeeGaugeCard label={t('overallOee')} value={oee.oee} status={oee.oeeStatus} primary /></div>
        <OeeGaugeCard label={t('availability')} value={oee.availability} status={oee.availabilityStatus} />
        <OeeGaugeCard label={t('performance')} value={oee.performance} status={oee.performanceStatus} />
        <OeeGaugeCard label={t('quality')} value={oee.quality} status={oee.qualityStatus} />
      </div>
      <div className="grid grid-cols-3 divide-x divide-blue-100 rounded-lg border border-blue-100/70 bg-gradient-to-r from-blue-50/60 to-slate-50 py-2 text-center">
        <div><p className="text-[10px] uppercase text-slate-400">{t('planned')}</p><p className="font-bold text-slate-700">{oee.plannedTimeMinutes}m</p></div>
        <div><p className="text-[10px] uppercase text-slate-400">{t('run')}</p><p className="font-bold text-emerald-700">{oee.runTimeMinutes}m</p></div>
        <div><p className="text-[10px] uppercase text-slate-400">{t('stop')}</p><p className="font-bold text-rose-600">{oee.stopTimeMinutes}m</p></div>
      </div>
    </section>
  )
}
