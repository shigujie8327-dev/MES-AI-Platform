import { useManagementI18n } from '../../i18n/management'

export function RowStatusBadge({ value }: { value: string }) {
  const { mt } = useManagementI18n()
  const normalized = value.toLowerCase()
  const tone = normalized === 'running' || normalized === 'active'
    ? 'border-emerald-200 bg-emerald-50 text-emerald-700'
    : normalized === 'retired' || normalized === 'inactive'
      ? 'border-slate-300 bg-slate-100 text-slate-600'
      : 'border-amber-200 bg-amber-50 text-amber-700'
  return <span className={`inline-flex rounded-full border px-2 py-0.5 text-[10px] font-bold ${tone}`}>{mt(value)}</span>
}
