import { BarChart3, CircleGauge, ClipboardList, Factory, Settings } from 'lucide-react'
import { useI18n } from '../i18n'

export function BottomNavigation() {
  const { t } = useI18n()
  const items = [
    { label: t('overview'), icon: CircleGauge, active: true }, { label: t('production'), icon: Factory },
    { label: t('analytics'), icon: BarChart3 }, { label: t('events'), icon: ClipboardList }, { label: t('settings'), icon: Settings },
  ]
  return <nav className="dashboard-card mt-4 flex items-center justify-center gap-1 rounded-xl p-1.5 backdrop-blur xl:fixed xl:bottom-4 xl:left-1/2 xl:z-50 xl:mt-0 xl:w-max xl:-translate-x-1/2 xl:bg-white/92 xl:shadow-[0_12px_40px_rgba(15,23,42,.18)]">{items.map(({ label, icon: Icon, active }) => <button key={label} className={`flex min-w-24 items-center justify-center gap-2 rounded-lg px-4 py-2.5 text-xs font-bold transition ${active ? 'bg-gradient-to-r from-blue-700 to-blue-600 text-white shadow-[0_4px_12px_rgba(29,78,216,.22)]' : 'text-slate-500 hover:bg-blue-50 hover:text-blue-700'}`}><Icon size={15} />{label}</button>)}</nav>
}
