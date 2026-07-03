import type { SelectHTMLAttributes } from 'react'
import { Children, cloneElement, isValidElement, type ReactElement } from 'react'
import { useManagementI18n } from '../../i18n/management'

interface Props extends SelectHTMLAttributes<HTMLSelectElement> { label: string }

export function FilterSelect({ label, children, className = '', ...props }: Props) {
  const { mt } = useManagementI18n()
  const localizedChildren = Children.map(children, (child) => {
    if (!isValidElement(child)) return child
    const option = child as ReactElement<{ children?: string }>
    return typeof option.props.children === 'string' ? cloneElement(option, {}, mt(option.props.children)) : child
  })
  return <label className="grid min-w-36 gap-1"><span className="text-[9px] font-black uppercase tracking-wider text-slate-500">{mt(label)}</span><select {...props} className={`h-8 rounded-lg border border-slate-200 bg-white px-2 text-xs font-semibold text-slate-600 shadow-sm outline-none transition focus:border-blue-300 focus:ring-2 focus:ring-blue-50 ${className}`}>{localizedChildren}</select></label>
}
