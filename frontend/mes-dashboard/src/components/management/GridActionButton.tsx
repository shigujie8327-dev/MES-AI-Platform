import type { LucideIcon } from 'lucide-react'
import type { ButtonHTMLAttributes } from 'react'
import { useManagementI18n } from '../../i18n/management'

interface Props extends ButtonHTMLAttributes<HTMLButtonElement> {
  icon: LucideIcon
  label: string
  tone?: 'default' | 'primary' | 'danger'
}

export function GridActionButton({ icon: Icon, label, tone = 'default', className = '', ...props }: Props) {
  const { mt } = useManagementI18n()
  const toneClass = tone === 'primary'
    ? 'border-blue-500 bg-blue-500 text-white hover:bg-blue-600'
    : tone === 'danger'
      ? 'border-rose-200 bg-white text-rose-700 hover:bg-rose-50'
      : 'border-slate-200 bg-white text-slate-600 hover:border-blue-200 hover:bg-blue-50/70 hover:text-blue-700'
  return <button {...props} className={`inline-flex h-8 shrink-0 items-center gap-1.5 rounded-lg border px-2.5 text-[11px] font-bold shadow-[0_1px_2px_rgba(15,23,42,0.04)] transition disabled:cursor-not-allowed disabled:border-slate-100 disabled:bg-slate-50 disabled:text-slate-300 disabled:shadow-none ${toneClass} ${className}`}><Icon size={14} />{mt(label)}</button>
}
