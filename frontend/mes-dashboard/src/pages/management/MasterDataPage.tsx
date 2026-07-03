import { AlertCircle, Database, Plus, RefreshCw, Search } from 'lucide-react'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { getMasterData, type MasterDataRecord } from '../../api/masterData'

export interface MasterDataColumn { key: string; label: string }

interface Props {
  title: string
  description: string
  endpoint?: string
  columns: MasterDataColumn[]
}

function displayValue(value: unknown) {
  if (typeof value === 'boolean') return value ? 'Active' : 'Inactive'
  if (value === null || value === undefined || value === '') return '—'
  return String(value)
}

export function MasterDataPage({ title, description, endpoint, columns }: Props) {
  const [records, setRecords] = useState<MasterDataRecord[]>([])
  const [loading, setLoading] = useState(Boolean(endpoint))
  const [error, setError] = useState<string | null>(null)
  const [query, setQuery] = useState('')

  const load = useCallback(async () => {
    if (!endpoint) return
    setLoading(true); setError(null)
    try { setRecords(await getMasterData(endpoint)) }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to load master data.') }
    finally { setLoading(false) }
  }, [endpoint])

  useEffect(() => { void load() }, [load])
  const filtered = useMemo(() => records.filter((record) => JSON.stringify(record).toLowerCase().includes(query.toLowerCase())), [records, query])

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div><p className="text-xs font-black uppercase tracking-[.16em] text-blue-600">Master Data</p><h1 className="mt-1 text-3xl font-black text-slate-900">{title}</h1><p className="mt-1 text-sm text-slate-500">{description}</p></div>
        <button disabled className="flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2.5 text-sm font-bold text-white opacity-50" title="Create workflow follows in Sprint 6A"><Plus size={16} />New record</button>
      </div>
      {!endpoint ? (
        <div className="dashboard-card grid min-h-64 place-items-center rounded-xl p-8 text-center"><div><Database className="mx-auto text-blue-500" size={34} /><h2 className="mt-3 font-black text-slate-800">API connection coming next</h2><p className="mt-1 text-sm text-slate-500">The domain model and database table are ready. CRUD API wiring is the next step for this page.</p></div></div>
      ) : (
        <div className="dashboard-card overflow-hidden rounded-xl">
          <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 p-4">
            <label className="relative min-w-64 flex-1"><Search className="absolute left-3 top-2.5 text-slate-400" size={16} /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder={`Search ${title.toLowerCase()}`} className="h-10 w-full rounded-lg border border-slate-200 bg-slate-50 pl-9 pr-3 text-sm outline-none focus:border-blue-400 focus:bg-white" /></label>
            <button onClick={() => void load()} className="flex h-10 items-center gap-2 rounded-lg border border-slate-200 px-3 text-sm font-bold text-slate-600 hover:border-blue-300 hover:text-blue-700"><RefreshCw size={15} className={loading ? 'animate-spin' : ''} />Refresh</button>
          </div>
          {error ? <div className="flex items-center gap-2 p-6 text-sm font-semibold text-rose-700"><AlertCircle size={18} />{error}</div> : loading ? <div className="p-8 text-center text-sm text-slate-400">Loading {title.toLowerCase()}…</div> : (
            <div className="overflow-x-auto"><table className="w-full text-left text-sm"><thead className="bg-slate-50 text-[10px] uppercase tracking-wider text-slate-500"><tr>{columns.map((column) => <th key={column.key} className="px-4 py-3 font-black">{column.label}</th>)}</tr></thead><tbody className="divide-y divide-slate-100">{filtered.map((record, index) => <tr key={record.id ?? index} className="hover:bg-blue-50/40">{columns.map((column) => <td key={column.key} className="max-w-72 truncate px-4 py-3 text-slate-700">{displayValue(record[column.key])}</td>)}</tr>)}</tbody></table>{filtered.length === 0 && <div className="p-8 text-center text-sm text-slate-400">No records found.</div>}</div>
          )}
        </div>
      )}
    </div>
  )
}
