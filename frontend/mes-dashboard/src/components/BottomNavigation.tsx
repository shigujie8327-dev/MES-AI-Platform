import { BarChart3, CircleGauge, ClipboardList, Factory, Settings } from 'lucide-react'

export function BottomNavigation() {
  const items = [
    { label: 'Overview', icon: CircleGauge, active: true }, { label: 'Production', icon: Factory },
    { label: 'Analytics', icon: BarChart3 }, { label: 'Events', icon: ClipboardList }, { label: 'Settings', icon: Settings },
  ]
  return <nav className="dashboard-card mt-4 flex items-center justify-center gap-1 rounded-xl p-1.5 backdrop-blur lg:fixed lg:bottom-4 lg:left-1/2 lg:z-50 lg:mt-0 lg:w-max lg:-translate-x-1/2 lg:bg-white/92 lg:shadow-[0_12px_40px_rgba(15,23,42,.18)]">{items.map(({ label, icon: Icon, active }) => <button key={label} className={`flex min-w-24 items-center justify-center gap-2 rounded-lg px-4 py-2.5 text-xs font-bold transition ${active ? 'bg-gradient-to-r from-blue-700 to-blue-600 text-white shadow-[0_4px_12px_rgba(29,78,216,.22)]' : 'text-slate-500 hover:bg-blue-50 hover:text-blue-700'}`}><Icon size={15} />{label}</button>)}</nav>
}
