import { Boxes, ChevronRight, Database, ShieldCheck } from 'lucide-react'
import { Link } from 'react-router-dom'
import { useManagementI18n } from '../../i18n/management'

export function ManagementHomePage() {
  const { mt } = useManagementI18n()
  const stats = [
    { value: '7', label: 'Master data areas', icon: Boxes },
    { value: 'PostgreSQL', label: 'System of record', icon: Database },
    { value: 'Validated', label: 'Controlled workflows', icon: ShieldCheck },
  ]

  return (
    <div className="space-y-6">
      <div><p className="text-xs font-black uppercase tracking-[.16em] text-blue-600">Sprint 6A</p><h1 className="mt-1 text-3xl font-black text-slate-900">{mt('Master Data Maintenance')}</h1><p className="mt-2 max-w-2xl text-sm text-slate-500">{mt('Maintain the manufacturing reference data used by production execution, quality, alarms, maintenance, and future AI analysis.')}</p></div>
      <div className="grid gap-4 md:grid-cols-3">
        {stats.map(({ value, label, icon: Icon }) => <div key={label} className="dashboard-card rounded-xl p-5"><Icon className="text-blue-600" size={20} /><p className="mt-4 text-2xl font-black text-slate-900">{mt(value)}</p><p className="text-sm text-slate-500">{mt(label)}</p></div>)}
      </div>
      <Link to="/management/production-lines" className="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2.5 text-sm font-bold text-white shadow-sm hover:bg-blue-700">{mt('Open Production Lines')} <ChevronRight size={16} /></Link>
    </div>
  )
}
