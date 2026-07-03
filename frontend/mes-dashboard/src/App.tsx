import { useCallback, useEffect, useState } from 'react'
import { AlertCircle, Bot, ChevronRight, Radio, RefreshCw, Settings, ShieldCheck } from 'lucide-react'
import { Link } from 'react-router-dom'
import { getDashboardFilters, getLineOverview } from './api/dashboard'
import type { DashboardFilters, LineOverview } from './types/dashboard'
import { TopFilterBar } from './components/TopFilterBar'
import { InfoCards } from './components/InfoCards'
import { OeePanel } from './components/OeePanel'
import { LineStatusPanel } from './components/LineStatusPanel'
import { KpiPanel } from './components/KpiPanel'
import { HourlyProductionChart } from './components/HourlyProductionChart'
import { DowntimeGantt } from './components/DowntimeGantt'
import { BottomNavigation } from './components/BottomNavigation'
import { formatDateTime } from './utils/formatters'
import { useI18n } from './i18n'

function App() {
  const { language, setLanguage, t, translateValue } = useI18n()
  const [data, setData] = useState<LineOverview | null>(null)
  const [filters, setFilters] = useState<DashboardFilters | null>(null)
  const [lineId, setLineId] = useState('')
  const [shiftCalendarId, setShiftCalendarId] = useState('')
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [now, setNow] = useState(new Date())
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null)

  const loadInitial = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const [filterData, overview] = await Promise.all([getDashboardFilters(), getLineOverview()])
      setFilters(filterData); setData(overview)
      setLineId(filterData.defaultLineId ?? overview?.lineId ?? '')
      setShiftCalendarId(filterData.defaultShiftCalendarId ?? overview?.shiftCalendarId ?? '')
      if (overview) setLastUpdated(new Date())
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : t('unableLoad'))
    } finally { setLoading(false) }
  }, [t])

  useEffect(() => { void loadInitial() }, [loadInitial])
  useEffect(() => { const timer = window.setInterval(() => setNow(new Date()), 30_000); return () => window.clearInterval(timer) }, [])

  const refreshDashboard = useCallback(async (showSpinner = false) => {
    if (showSpinner) setRefreshing(true)
    setError(null)
    try {
      const overview = await getLineOverview(lineId || undefined, shiftCalendarId || undefined)
      setData(overview)
      if (overview) setLastUpdated(new Date())
    }
    catch (cause) { setError(cause instanceof Error ? cause.message : t('unableRefresh')) }
    finally { if (showSpinner) setRefreshing(false) }
  }, [lineId, shiftCalendarId, t])

  useEffect(() => {
    if (!filters) return
    const timer = window.setInterval(() => void refreshDashboard(false), 30_000)
    return () => window.clearInterval(timer)
  }, [filters, refreshDashboard])

  return (
    <div className="subtle-grid min-h-screen pb-8 xl:pb-24">
      <header className="industrial-header text-white shadow-[0_8px_30px_rgba(8,47,104,.22)]">
        <div className="relative mx-auto flex max-w-[1600px] items-center justify-between px-4 py-3.5 lg:px-6">
          <div className="flex items-center gap-3">
            <div className="grid h-11 w-11 place-items-center rounded-xl border border-white/25 bg-white/10 shadow-inner backdrop-blur"><Bot size={24} /></div>
            <div><h1 className="text-lg font-black tracking-tight">MES AI Platform</h1><div className="mt-0.5 flex items-center gap-1 text-[10px] font-semibold uppercase tracking-[.16em] text-blue-100"><span>{t('demoFactory')}</span><ChevronRight size={10} /><span>{t('shanghaiPlant')}</span></div></div>
          </div>
          <div className="flex items-center gap-3">
            <Link to="/management" aria-label="Management Console" className="flex items-center gap-2 rounded-lg border border-white/25 bg-white/10 px-3 py-2 text-xs font-bold text-white transition hover:bg-white/20"><Settings size={14} /><span className="hidden md:inline">{language === 'zh' ? '管理控制台' : 'Management'}</span></Link>
            <button onClick={() => setLanguage(language === 'en' ? 'zh' : 'en')} className="rounded-lg border border-white/25 bg-white/10 px-3 py-2 text-xs font-bold text-white transition hover:bg-white/20" aria-label="Switch language">{language === 'en' ? t('chinese') : t('english')}</button>
            <div className="hidden items-center gap-5 sm:flex">
              <div className="flex items-center gap-2 rounded-full border border-white/15 bg-slate-950/15 px-3 py-1.5 backdrop-blur-sm"><ShieldCheck size={14} className="text-sky-200" /><span className="text-[10px] font-bold uppercase tracking-wider text-blue-50">{t('systemHealthy')}</span></div>
              <div className="text-right"><div className="flex items-center justify-end gap-2 text-xs font-semibold text-blue-50"><span className="live-dot relative h-2 w-2 rounded-full bg-emerald-400" /><Radio size={13} className="text-emerald-300" /><span>{t('dataLive')}</span></div><p className="mt-0.5 text-[9px] text-blue-100">{lastUpdated ? `${t('updated')} ${formatDateTime(lastUpdated)}` : t('connecting')}</p></div>
              <div className="border-l border-white/20 pl-5 text-right"><p className="text-sm font-extrabold">{now.toLocaleTimeString(language === 'zh' ? 'zh-CN' : 'en-US', { hour: '2-digit', minute: '2-digit' })}</p><p className="text-[10px] text-blue-100">{now.toLocaleDateString(language === 'zh' ? 'zh-CN' : 'en-US', { weekday: 'short', month: 'short', day: 'numeric' })}</p></div>
            </div>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-[1600px] space-y-3.5 px-3 pt-4 lg:px-5">
        <TopFilterBar filters={filters} lineId={lineId} shiftCalendarId={shiftCalendarId} loading={loading || refreshing} onLineChange={setLineId} onShiftChange={setShiftCalendarId} onApply={() => void refreshDashboard(true)} />

        {loading && !data && <LoadingState />}
        {error && !data && <ErrorState message={error} onRetry={() => void loadInitial()} />}
        {!loading && !error && !data && <EmptyState />}
        {data && <>
          {error && <div className="flex items-center gap-2 rounded-md border border-amber-200 bg-amber-50 px-4 py-2 text-xs font-semibold text-amber-800"><AlertCircle size={15} />{t('refreshFailed')}: {error}. {t('showingSnapshot')}</div>}
          <div className="flex flex-wrap items-center justify-between gap-3 px-1 py-1">
            <div><p className="section-kicker mb-1 text-[9px] font-black uppercase text-blue-600">{t('productionControlCenter')}</p><h2 className="text-xl font-black tracking-tight text-slate-900">{data.lineCode} <span className="font-semibold text-slate-500">{data.lineName}</span></h2><p className="mt-0.5 text-xs text-slate-500">{translateValue(data.shiftName)} · {data.workDate} · {t('productionRun')} {data.productionRunId.slice(0, 8)}</p></div>
            <span className="flex items-center gap-2 rounded-full border border-emerald-200 bg-white px-3.5 py-1.5 text-xs font-extrabold text-emerald-700 shadow-sm"><span className="live-dot relative h-2 w-2 rounded-full bg-emerald-500" />{translateValue(data.lineStatus.status)}</span>
          </div>
          <InfoCards data={data} />
          <section className="grid gap-3 xl:grid-cols-12">
            <div className="xl:col-span-6"><OeePanel oee={data.oee} /></div>
            <div className="xl:col-span-3"><LineStatusPanel status={data.lineStatus} /></div>
            <div className="xl:col-span-3"><KpiPanel kpi={data.kpi} /></div>
          </section>
          <section className="grid gap-3 xl:grid-cols-12">
            <div className="xl:col-span-7"><HourlyProductionChart data={data.hourlyProduction} /></div>
            <div className="xl:col-span-5"><DowntimeGantt data={data.downtimeEvents} /></div>
          </section>
          <BottomNavigation />
        </>}
      </main>
    </div>
  )
}

function LoadingState() {
  const { t } = useI18n()
  return <div className="space-y-3" aria-label={t('loadingDashboard')}><div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">{Array.from({ length: 4 }).map((_, index) => <div key={index} className="h-24 animate-pulse rounded-lg bg-white shadow-sm" />)}</div><div className="grid gap-3 xl:grid-cols-3">{Array.from({ length: 3 }).map((_, index) => <div key={index} className="h-80 animate-pulse rounded-lg bg-white shadow-sm" />)}</div></div>
}

function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  const { t } = useI18n()
  return <div className="dashboard-card grid min-h-72 place-items-center rounded-lg p-8 text-center"><div><AlertCircle className="mx-auto text-rose-500" size={36} /><h2 className="mt-3 text-lg font-black text-slate-800">{t('dashboardUnavailable')}</h2><p className="mt-1 text-sm text-slate-500">{message}</p><button onClick={onRetry} className="mx-auto mt-4 flex items-center gap-2 rounded-md bg-blue-700 px-4 py-2 text-sm font-bold text-white"><RefreshCw size={15} />{t('tryAgain')}</button></div></div>
}

function EmptyState() {
  const { t } = useI18n()
  return <div className="dashboard-card grid min-h-72 place-items-center rounded-lg p-8 text-center"><div><div className="mx-auto grid h-12 w-12 place-items-center rounded-full bg-slate-100 text-slate-400">—</div><h2 className="mt-3 text-lg font-black text-slate-800">{t('noDashboardData')}</h2><p className="mt-1 text-sm text-slate-500">{t('noProductionRun')}</p></div></div>
}

export default App
