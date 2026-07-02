import { useCallback, useEffect, useState } from 'react'
import { AlertCircle, Bot, Radio, RefreshCw } from 'lucide-react'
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

function App() {
  const [data, setData] = useState<LineOverview | null>(null)
  const [filters, setFilters] = useState<DashboardFilters | null>(null)
  const [lineId, setLineId] = useState('')
  const [shiftCalendarId, setShiftCalendarId] = useState('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [now, setNow] = useState(new Date())

  const loadInitial = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const [filterData, overview] = await Promise.all([getDashboardFilters(), getLineOverview()])
      setFilters(filterData); setData(overview)
      setLineId(filterData.defaultLineId ?? overview.lineId)
      setShiftCalendarId(filterData.defaultShiftCalendarId ?? overview.shiftCalendarId)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Unable to load dashboard data.')
    } finally { setLoading(false) }
  }, [])

  useEffect(() => { void loadInitial() }, [loadInitial])
  useEffect(() => { const timer = window.setInterval(() => setNow(new Date()), 30_000); return () => window.clearInterval(timer) }, [])

  const applyFilters = async () => {
    if (!lineId || !shiftCalendarId) return
    setLoading(true); setError(null)
    try { setData(await getLineOverview(lineId, shiftCalendarId)) }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to refresh dashboard data.') }
    finally { setLoading(false) }
  }

  return (
    <div className="subtle-grid min-h-screen bg-[#eef2f6] pb-6">
      <header className="bg-gradient-to-r from-[#0d458b] via-[#0d5eb5] to-[#0879c9] text-white shadow-md">
        <div className="mx-auto flex max-w-[1600px] items-center justify-between px-4 py-3 lg:px-6">
          <div className="flex items-center gap-3">
            <div className="grid h-10 w-10 place-items-center rounded-lg border border-white/20 bg-white/10"><Bot size={23} /></div>
            <div><h1 className="text-lg font-black tracking-tight">MES AI Platform</h1><p className="text-[10px] font-semibold uppercase tracking-[.2em] text-blue-100">Shopfloor online dashboard</p></div>
          </div>
          <div className="hidden items-center gap-5 sm:flex">
            <div className="flex items-center gap-2 text-xs font-semibold text-blue-50"><Radio size={14} className="text-emerald-300" /><span>Data live</span></div>
            <div className="border-l border-white/20 pl-5 text-right"><p className="text-sm font-extrabold">{now.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</p><p className="text-[10px] text-blue-100">{now.toLocaleDateString([], { weekday: 'short', month: 'short', day: 'numeric' })}</p></div>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-[1600px] space-y-3 px-3 pt-3 lg:px-5">
        <TopFilterBar filters={filters} lineId={lineId} shiftCalendarId={shiftCalendarId} loading={loading} onLineChange={setLineId} onShiftChange={setShiftCalendarId} onApply={() => void applyFilters()} />

        {loading && !data && <LoadingState />}
        {error && !data && <ErrorState message={error} onRetry={() => void loadInitial()} />}
        {data && <>
          {error && <div className="flex items-center gap-2 rounded-md border border-amber-200 bg-amber-50 px-4 py-2 text-xs font-semibold text-amber-800"><AlertCircle size={15} />Refresh failed: {error}. Showing the last successful snapshot.</div>}
          <div className="flex flex-wrap items-center justify-between gap-2 px-1">
            <div><h2 className="text-xl font-black tracking-tight text-slate-800">{data.lineCode} <span className="font-semibold text-slate-500">{data.lineName}</span></h2><p className="text-xs text-slate-500">{data.shiftName} · {data.workDate} · Production run {data.productionRunId.slice(0, 8)}</p></div>
            <span className="rounded-full border border-emerald-200 bg-emerald-50 px-3 py-1 text-xs font-bold text-emerald-700">● {data.lineStatus.status}</span>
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
  return <div className="space-y-3" aria-label="Loading dashboard"><div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">{Array.from({ length: 4 }).map((_, index) => <div key={index} className="h-24 animate-pulse rounded-lg bg-white shadow-sm" />)}</div><div className="grid gap-3 xl:grid-cols-3">{Array.from({ length: 3 }).map((_, index) => <div key={index} className="h-80 animate-pulse rounded-lg bg-white shadow-sm" />)}</div></div>
}

function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  return <div className="dashboard-card grid min-h-72 place-items-center rounded-lg p-8 text-center"><div><AlertCircle className="mx-auto text-rose-500" size={36} /><h2 className="mt-3 text-lg font-black text-slate-800">Dashboard unavailable</h2><p className="mt-1 text-sm text-slate-500">{message}</p><button onClick={onRetry} className="mx-auto mt-4 flex items-center gap-2 rounded-md bg-blue-700 px-4 py-2 text-sm font-bold text-white"><RefreshCw size={15} />Try again</button></div></div>
}

export default App
