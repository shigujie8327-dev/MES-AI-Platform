import {
  BellRing, Bot, BookOpen, ChevronRight, ClipboardCheck, Clock3, Cpu,
  Factory, Gauge, LayoutDashboard, OctagonX, Package, PanelLeftClose,
  PanelLeftOpen, ScanSearch, Settings, ShieldCheck, Wrench,
} from 'lucide-react'
import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import { useI18n } from '../i18n'
import { useManagementI18n } from '../i18n/management'

const masterDataLinks = [
  ['Production Lines', '/management/production-lines', Factory],
  ['Machines', '/management/machines', Cpu],
  ['Materials', '/management/materials', Package],
  ['Shifts', '/management/shifts', Clock3],
  ['Downtime Reasons', '/management/downtime-reasons', OctagonX],
  ['Defect Reasons', '/management/defect-reasons', ScanSearch],
  ['Alarm Definitions', '/management/alarm-definitions', BellRing],
] as const

const executionLinks = [
  ['Production Orders', '/management/production-orders', ClipboardCheck],
  ['Production Runs', '/management/production-runs', Factory],
  ['Hourly Production', '/management/hourly-production', Clock3],
  ['Downtime Events', '/management/downtime-events', OctagonX],
] as const

const qualityLinks = [
  ['Quality Inspections', '/management/quality-inspections', ClipboardCheck],
  ['Defect Records', '/management/defect-records', ScanSearch],
] as const

const alarmLinks = [['Alarm Events', '/management/alarm-events', BellRing]] as const

const maintenanceLinks = [
  ['Maintenance Requests', '/management/maintenance-requests', Wrench],
  ['Maintenance Work Orders', '/management/maintenance-work-orders', ClipboardCheck],
] as const

const comingSoonGroups = [
  ['AI Copilot', Bot], ['Knowledge Base', BookOpen], ['Settings', Settings],
] as const

export function ManagementLayout() {
  const { language, setLanguage } = useI18n()
  const { mt } = useManagementI18n()
  const [collapsed, setCollapsed] = useState(() => localStorage.getItem('mes-management-sidebar') === 'collapsed')
  const toggleSidebar = () => {
    const next = !collapsed
    setCollapsed(next)
    localStorage.setItem('mes-management-sidebar', next ? 'collapsed' : 'expanded')
  }
  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-semibold transition ${collapsed ? 'justify-center' : ''} ${isActive ? 'bg-blue-600 text-white shadow-sm' : 'text-slate-300 hover:bg-white/10 hover:text-white'}`

  return (
    <div className="min-h-screen bg-slate-100">
      <aside className={`fixed inset-y-0 z-40 overflow-y-auto bg-slate-950 text-white transition-[width] duration-200 ${collapsed ? 'w-20' : 'w-72'}`}>
        <div className={`flex items-center border-b border-white/10 py-5 ${collapsed ? 'justify-center px-2' : 'gap-3 px-5'}`}>
          <div className="grid h-10 w-10 place-items-center rounded-xl bg-blue-600"><Gauge size={21} /></div>
          {!collapsed && <div><p className="font-black">MES AI Platform</p><p className="text-[10px] uppercase tracking-[.18em] text-slate-400">{mt('Management Console')}</p></div>}
        </div>
        <nav className="space-y-5 p-4">
          <section>
            {!collapsed && <p className="mb-2 px-3 text-[10px] font-black uppercase tracking-[.16em] text-slate-500">{mt('Dashboard')}</p>}
            <NavLink to="/" className={linkClass} title={mt('Shopfloor Dashboard')}><LayoutDashboard size={16} />{!collapsed && mt('Shopfloor Dashboard')}</NavLink>
          </section>
          <section>
            {!collapsed && <p className="mb-2 px-3 text-[10px] font-black uppercase tracking-[.16em] text-slate-500">{mt('Master Data')}</p>}
            <div className="space-y-1">{masterDataLinks.map(([label, to, Icon]) => <NavLink key={to} to={to} className={linkClass} title={mt(label)}><Icon size={15} />{!collapsed && mt(label)}</NavLink>)}</div>
          </section>
          <section>
            {!collapsed && <p className="mb-2 px-3 text-[10px] font-black uppercase tracking-[.16em] text-slate-500">{mt('Execution')}</p>}
            <div className="space-y-1">{executionLinks.map(([label, to, Icon]) => <NavLink key={to} to={to} className={linkClass} title={mt(label)}><Icon size={15} />{!collapsed && mt(label)}</NavLink>)}</div>
          </section>
          {[["Quality", qualityLinks], ["Alarm", alarmLinks], ["Maintenance", maintenanceLinks]].map(([group, links]) => <section key={group as string}>
            {!collapsed && <p className="mb-2 px-3 text-[10px] font-black uppercase tracking-[.16em] text-slate-500">{mt(group as string)}</p>}
            <div className="space-y-1">{(links as typeof qualityLinks).map(([label, to, Icon]) => <NavLink key={to} to={to} className={linkClass} title={mt(label)}><Icon size={15} />{!collapsed && mt(label)}</NavLink>)}</div>
          </section>)}
          <section className="space-y-1">
            {comingSoonGroups.map(([label, Icon]) => (
              <div key={label} className={`flex cursor-not-allowed items-center rounded-lg px-3 py-2 text-sm font-semibold text-slate-600 ${collapsed ? 'justify-center' : 'justify-between'}`} title={`${mt(label)} · ${mt('Coming Soon')}`}>
                <span className="flex items-center gap-2"><Icon size={15} />{!collapsed && mt(label)}</span>{!collapsed && <span className="rounded bg-slate-800 px-1.5 py-0.5 text-[8px] uppercase text-slate-500">{mt('Soon')}</span>}
              </div>
            ))}
          </section>
        </nav>
      </aside>
      <div className={`min-w-0 transition-[margin] duration-200 ${collapsed ? 'ml-20' : 'ml-72'}`}>
        <header className="sticky top-0 z-30 flex h-16 items-center justify-between border-b border-slate-200 bg-white/95 px-5 backdrop-blur lg:px-8">
          <div className="flex items-center gap-3"><button onClick={toggleSidebar} className="grid h-9 w-9 place-items-center rounded-lg border border-slate-200 text-slate-600 hover:border-blue-300 hover:text-blue-700" aria-label={mt(collapsed ? 'Expand sidebar' : 'Collapse sidebar')}>{collapsed ? <PanelLeftOpen size={17} /> : <PanelLeftClose size={17} />}</button><div className="flex items-center gap-2 text-sm text-slate-500"><ShieldCheck size={17} className="text-blue-600" /><span className="font-bold text-slate-800">{mt('Management Console')}</span><ChevronRight size={14} /><span className="hidden sm:inline">{mt('Master Data')}</span></div></div>
          <button onClick={() => setLanguage(language === 'en' ? 'zh' : 'en')} className="rounded-lg border border-slate-200 bg-slate-50 px-3 py-2 text-xs font-bold text-slate-700 hover:border-blue-300 hover:text-blue-700">{language === 'en' ? '中文' : 'EN'}</button>
        </header>
        <main className="p-4 lg:p-8"><Outlet /></main>
      </div>
    </div>
  )
}
