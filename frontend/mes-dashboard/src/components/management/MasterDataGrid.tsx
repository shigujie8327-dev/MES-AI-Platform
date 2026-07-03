import type { ReactNode } from 'react'
import { useManagementI18n } from '../../i18n/management'

export interface GridColumn<T> {
  key: string
  label: string
  width?: string
  render: (row: T) => ReactNode
}

interface Props<T extends { id: string }> {
  rows: T[]
  columns: GridColumn<T>[]
  selectedId: string | null
  onSelect: (row: T) => void
  loading: boolean
  error: string | null
  entityName?: string
}

export function MasterDataGrid<T extends { id: string }>({ rows, columns, selectedId, onSelect, loading, error, entityName = 'records' }: Props<T>) {
  const { mt } = useManagementI18n()
  return <div className="max-h-[calc(100vh-24rem)] min-h-72 overflow-auto bg-white">
    <table className="min-w-[2300px] border-separate border-spacing-0 text-left text-[11px]">
      <thead className="sticky top-0 z-10 bg-blue-50 text-slate-700 shadow-[inset_0_-1px_0_#bfdbfe]"><tr><th className="w-10 border-r border-blue-100 px-3 py-2.5"><span className="sr-only">{mt('Select')}</span></th>{columns.map((column) => <th key={column.key} className="whitespace-nowrap border-r border-blue-100 px-3 py-2.5 text-[10px] font-black uppercase tracking-wide" style={{ width: column.width }}>{mt(column.label)}</th>)}</tr></thead>
      <tbody className="divide-y divide-slate-200 bg-white">
        {rows.map((row) => <tr key={row.id} onClick={() => onSelect(row)} className={`cursor-pointer transition ${selectedId === row.id ? 'bg-blue-50 ring-1 ring-inset ring-blue-200' : 'odd:bg-white even:bg-slate-50/50 hover:bg-sky-50/70'}`}><td className="border-r border-slate-100 px-3 py-2"><input className="accent-blue-500" type="checkbox" checked={selectedId === row.id} onChange={() => onSelect(row)} onClick={(event) => event.stopPropagation()} aria-label={`Select row ${row.id}`} /></td>{columns.map((column) => <td key={column.key} className="max-w-64 truncate border-r border-slate-100 px-3 py-2 text-slate-600">{column.render(row)}</td>)}</tr>)}
      </tbody>
    </table>
    {loading && <div className="grid min-h-56 place-items-center bg-white text-sm font-semibold text-slate-400">{mt('Loading')} {mt(entityName)}…</div>}
    {!loading && error && <div className="grid min-h-56 place-items-center bg-rose-50 p-8 text-sm font-semibold text-rose-700">{error}</div>}
    {!loading && !error && rows.length === 0 && <div className="grid min-h-56 place-items-center bg-white text-sm font-semibold text-slate-400">{mt('No')} {mt(entityName)} {mt('match the current filters.')}</div>}
  </div>
}
