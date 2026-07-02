import { BarChart3, CircleGauge, ClipboardList, Factory, Settings } from 'lucide-react'

export function BottomNavigation() {
  const items = [
    { label: 'Overview', icon: CircleGauge, active: true }, { label: 'Production', icon: Factory },
    { label: 'Analytics', icon: BarChart3 }, { label: 'Events', icon: ClipboardList }, { label: 'Settings', icon: Settings },
  ]
  return <nav className="dashboard-card mt-4 flex items-center justify-center gap-1 rounded-lg p-1.5">{items.map(({ label, icon: Icon, active }) => <button key={label} className={`flex min-w-24 items-center justify-center gap-2 rounded-md px-4 py-2 text-xs font-bold transition ${active ? 'bg-blue-700 text-white shadow' : 'text-slate-500 hover:bg-slate-100'}`}><Icon size={15} />{label}</button>)}</nav>
}
