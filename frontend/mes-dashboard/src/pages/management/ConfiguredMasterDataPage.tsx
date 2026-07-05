import { Ban, Calculator, Copy, Download, Filter, Pencil, Plus, RefreshCw, Search, Trash2, X } from 'lucide-react'
import { useCallback, useEffect, useMemo, useRef, useState, type FormEvent } from 'react'
import { createMasterData, deleteMasterData, getMasterData, recalculateProductionRun, updateMasterData, type MasterDataRecord } from '../../api/masterData'
import { FilterSelect } from '../../components/management/FilterSelect'
import { GridActionButton } from '../../components/management/GridActionButton'
import { ManagementToolbar } from '../../components/management/ManagementToolbar'
import { MasterDataGrid, type GridColumn } from '../../components/management/MasterDataGrid'
import { RowStatusBadge } from '../../components/management/RowStatusBadge'
import { useManagementI18n } from '../../i18n/management'

type FieldType = 'text' | 'textarea' | 'select' | 'time' | 'datetime-local' | 'number' | 'checkbox'
export interface ConfigField {
  key: string; label: string; type?: FieldType; required?: boolean; maxLength?: number
  options?: string[]; defaultValue?: string | number | boolean; wide?: boolean
  lookupEndpoint?: string
}
export interface ConfigColumn { key: string; label: string; width?: string; lookupEndpoint?: string; badge?: boolean; trueLabel?: string; falseLabel?: string }
export interface ConfigFilter { key: string; label: string; lookupEndpoint?: string; trueLabel?: string; falseLabel?: string }
export interface MasterDataConfig {
  title: string; subtitle: string; eyebrow: string; endpoint: string; entityName: string
  searchPlaceholder: string; fields: ConfigField[]; columns: ConfigColumn[]; filters: ConfigFilter[]
  deleteMode?: boolean; recalculateOee?: boolean
}

const padDatePart = (value: number) => String(value).padStart(2, '0')
const toDateTimeLocalValue = (value: unknown) => {
  if (!value) return ''
  const date = new Date(String(value))
  if (Number.isNaN(date.getTime())) return String(value)
  return `${date.getFullYear()}-${padDatePart(date.getMonth() + 1)}-${padDatePart(date.getDate())}T${padDatePart(date.getHours())}:${padDatePart(date.getMinutes())}`
}
const normalizeSubmitValue = (field: ConfigField, value: unknown) => {
  if (value === '') return undefined
  if (field.type === 'datetime-local') {
    const date = new Date(String(value))
    return Number.isNaN(date.getTime()) ? value : date.toISOString()
  }
  return value
}
const recordLabel = (item?: MasterDataRecord) => {
  if (!item) return '—'
  return String(item.code ?? item.runNo ?? item.orderNo ?? item.workOrderNo ?? item.name ?? item.workDate ?? item.description ?? item.id ?? '—')
}

export function ConfiguredMasterDataPage({ config }: { config: MasterDataConfig }) {
  const { mt } = useManagementI18n()
  const [records, setRecords] = useState<MasterDataRecord[]>([])
  const [lookups, setLookups] = useState<Record<string, MasterDataRecord[]>>({})
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [message, setMessage] = useState<string | null>(null)
  const [modalMode, setModalMode] = useState<'add' | 'edit' | null>(null)
  const [form, setForm] = useState<MasterDataRecord>({})
  const [search, setSearch] = useState('')
  const [filterValues, setFilterValues] = useState<Record<string, string>>({})
  const [pageSize, setPageSize] = useState(25)
  const searchRef = useRef<HTMLInputElement>(null)

  const lookupEndpoints = useMemo(() => [...new Set([...config.fields, ...config.columns, ...config.filters].map((item) => item.lookupEndpoint).filter((value): value is string => Boolean(value)))], [config])
  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const [data, ...lookupData] = await Promise.all([getMasterData(config.endpoint), ...lookupEndpoints.map(getMasterData)])
      setRecords(data)
      setLookups(Object.fromEntries(lookupEndpoints.map((endpoint, index) => [endpoint, lookupData[index]])))
      setSelectedId((current) => current && data.some((record) => record.id === current) ? current : null)
    } catch (cause) { setError(cause instanceof Error ? cause.message : `Unable to load ${config.entityName}.`) }
    finally { setLoading(false) }
  }, [config, lookupEndpoints])

  useEffect(() => { void load() }, [load])
  const selected = records.find((record) => record.id === selectedId) ?? null
  const optionValues = (key: string) => [...new Set(records.map((record) => String(record[key] ?? '')).filter(Boolean))].sort()
  const lookupLabel = (endpoint: string, value: unknown) => recordLabel(lookups[endpoint]?.find((record) => record.id === value))
  const filtered = useMemo(() => records.filter((record) => {
    const needle = search.toLowerCase()
    const matchesSearch = !needle || config.fields.some((field) => String(record[field.key] ?? '').toLowerCase().includes(needle))
    return matchesSearch && config.filters.every((filter) => !filterValues[filter.key] || String(record[filter.key]) === filterValues[filter.key])
  }).slice(0, pageSize), [records, search, config, filterValues, pageSize])

  const columns: GridColumn<MasterDataRecord>[] = config.columns.map((column) => ({
    key: column.key, label: column.label, width: column.width,
    render: (row) => {
      const value = row[column.key]
      if (column.key === 'defectRate') {
        const inspected = Number(row.qtyInspected ?? 0)
        return inspected > 0 ? `${(Number(row.qtyDefective ?? 0) / inspected * 100).toFixed(2)}%` : '0.00%'
      }
      if (column.lookupEndpoint) return lookupLabel(column.lookupEndpoint, value)
      if (column.badge || typeof value === 'boolean') return <RowStatusBadge value={typeof value === 'boolean' ? (value ? column.trueLabel ?? 'Active' : column.falseLabel ?? 'Inactive') : String(value || 'Unknown')} />
      if (column.key === 'updatedAt' || column.key.toLowerCase().includes('time') || column.key.startsWith('planned')) return value ? new Date(String(value)).toLocaleString() : '—'
      return column.key === 'code' ? <strong className="text-slate-800">{String(value ?? '—')}</strong> : String(value ?? '—')
    },
  }))

  const makeDefaults = () => Object.fromEntries(config.fields.map((field) => [field.key, field.defaultValue ?? (field.type === 'checkbox' ? false : '')]))
  const editableInput = (record: MasterDataRecord) => Object.fromEntries(config.fields.map((field) => [
    field.key,
    field.type === 'datetime-local'
      ? toDateTimeLocalValue(record[field.key])
      : record[field.key] ?? (field.type === 'checkbox' ? false : ''),
  ]))
  const openAdd = () => { setForm(makeDefaults()); setModalMode('add') }
  const openEdit = () => { if (selected) { setForm(editableInput(selected)); setModalMode('edit') } }
  const openCopy = () => {
    if (!selected) return
    const input = editableInput(selected)
    if (typeof input.code === 'string') input.code = `${input.code.slice(0, 94)}-COPY`
    if (typeof input.runNo === 'string') input.runNo = `${input.runNo.slice(0, 94)}-COPY`
    if (typeof input.orderNo === 'string') input.orderNo = `${input.orderNo.slice(0, 94)}-COPY`
    if (typeof input.workOrderNo === 'string') input.workOrderNo = `${input.workOrderNo.slice(0, 94)}-COPY`
    if (typeof input.name === 'string') input.name = `${input.name.slice(0, 194)} Copy`
    if ('isActive' in input) input.isActive = true
    setForm(input); setModalMode('add')
  }
  const submit = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setError(null)
    try {
      const input = Object.fromEntries(config.fields
        .map((field) => [field.key, normalizeSubmitValue(field, form[field.key])] as const)
        .filter(([, value]) => value !== undefined))
      if (modalMode === 'edit' && selected?.id) await updateMasterData(config.endpoint, selected.id, input)
      else await createMasterData(config.endpoint, input)
      setModalMode(null); await load()
    } catch (cause) { setError(cause instanceof Error ? cause.message : `Unable to save ${config.entityName}.`) }
    finally { setSaving(false) }
  }
  const disable = async () => {
    if (!selected?.id || !window.confirm(`Disable ${String(selected.code ?? config.entityName)}?`)) return
    try { await updateMasterData(config.endpoint, selected.id, { ...editableInput(selected), isActive: false }); await load() }
    catch (cause) { setError(cause instanceof Error ? cause.message : `Unable to disable ${config.entityName}.`) }
  }
  const remove = async () => {
    if (!selected?.id || !window.confirm(`Delete selected ${config.entityName}?`)) return
    try { await deleteMasterData(config.endpoint, selected.id); await load() }
    catch (cause) { setError(cause instanceof Error ? cause.message : `Unable to delete ${config.entityName}.`) }
  }
  const recalculate = async () => {
    if (!selected?.id) return
    setMessage(null); setError(null)
    try { const result = await recalculateProductionRun(selected.id); setMessage(result.message ?? 'OEE/KPI records updated successfully.') }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to recalculate OEE.') }
  }
  const exportCsv = () => {
    const rows = filtered.map((record) => config.columns.map((column) => record[column.key] ?? ''))
    const csv = [config.columns.map((column) => column.label), ...rows].map((row) => row.map((value) => `"${String(value).replaceAll('"', '""')}"`).join(',')).join('\n')
    const link = document.createElement('a'); link.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' })); link.download = `${config.endpoint.replace('/', '')}.csv`; link.click(); URL.revokeObjectURL(link.href)
  }

  return <div className="space-y-3"><div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-[0_8px_28px_rgba(15,23,42,0.06)]">
    <div className="flex items-end justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 via-white to-blue-50 px-5 pt-4"><div className="pb-4"><p className="text-[10px] font-black uppercase tracking-[.18em] text-blue-500">{mt(config.eyebrow)}</p><h1 className="mt-0.5 text-xl font-black text-slate-800">{mt(config.title)}</h1><p className="text-xs text-slate-500">{mt(config.subtitle)}</p></div><div className="rounded-t-lg border-x border-t border-blue-100 bg-blue-50 px-8 py-2 text-xs font-extrabold text-blue-700">{mt(config.title)}</div></div>
    <div className="flex flex-wrap items-end gap-2.5 border-b border-slate-200 bg-slate-50/70 px-4 py-3">
      <label className="grid min-w-64 flex-1 gap-1"><span className="text-[9px] font-black uppercase tracking-wider text-slate-500">{mt('Search')}</span><span className="relative"><Search className="absolute left-2.5 top-2 text-slate-400" size={14} /><input ref={searchRef} value={search} onChange={(event) => setSearch(event.target.value)} placeholder={mt(config.searchPlaceholder)} className="h-8 w-full rounded-lg border border-slate-200 bg-white pl-8 pr-2 text-xs text-slate-700 shadow-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50" /></span></label>
      {config.filters.map((filter) => <FilterSelect key={filter.key} label={filter.label} value={filterValues[filter.key] ?? ''} onChange={(event) => setFilterValues({ ...filterValues, [filter.key]: event.target.value })}><option value="">{mt('All')}</option>{filter.lookupEndpoint ? lookups[filter.lookupEndpoint]?.map((item) => <option key={String(item.id)} value={String(item.id)}>{recordLabel(item)}</option>) : optionValues(filter.key).map((value) => <option key={value} value={value}>{mt(value === 'true' ? filter.trueLabel ?? 'Active' : value === 'false' ? filter.falseLabel ?? 'Inactive' : value)}</option>)}</FilterSelect>)}
      <FilterSelect label="Page Size" value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))} className="min-w-20"><option>25</option><option>50</option><option>100</option><option>200</option></FilterSelect>
    </div>
    <ManagementToolbar><GridActionButton icon={Filter} label="Filter" onClick={() => searchRef.current?.focus()} /><GridActionButton icon={RefreshCw} label="Refresh" onClick={() => void load()} /><GridActionButton icon={Plus} label="Add" tone="primary" onClick={openAdd} /><GridActionButton icon={Pencil} label="Edit" disabled={!selected} onClick={openEdit} /><GridActionButton icon={Copy} label="Copy" disabled={!selected} onClick={openCopy} />{config.deleteMode ? <GridActionButton icon={Trash2} label="Delete" tone="danger" disabled={!selected} onClick={() => void remove()} /> : <GridActionButton icon={Ban} label="Disable" tone="danger" disabled={!selected || selected.isActive === false} onClick={() => void disable()} />}{config.recalculateOee && <GridActionButton icon={Calculator} label="Recalculate OEE" tone="primary" disabled={!selected} onClick={() => void recalculate()} />}<GridActionButton icon={Download} label="Export" onClick={exportCsv} /></ManagementToolbar>
    {message && <div className="border-b border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-bold text-emerald-700">{message}</div>}
    <div className="flex items-center justify-between border-b border-slate-200 bg-white px-4 py-2 text-[10px] font-semibold text-slate-500"><span>{filtered.length} / {records.length} {mt(config.entityName)} · {selected ? `${mt('Selected')} ${String(selected.code ?? selected.id)}` : mt('No row selected')}</span><span>{mt('Single selection mode')}</span></div>
    <MasterDataGrid rows={filtered.map((record) => ({ ...record, id: String(record.id) }))} columns={columns} selectedId={selectedId} onSelect={(row) => setSelectedId(row.id === selectedId ? null : row.id)} loading={loading} error={error} entityName={config.entityName} />
  </div>{modalMode && <ConfiguredModal config={config} mode={modalMode} form={form} lookups={lookups} saving={saving} onChange={setForm} onClose={() => setModalMode(null)} onSubmit={submit} />}</div>
}

function ConfiguredModal({ config, mode, form, lookups, saving, onChange, onClose, onSubmit }: { config: MasterDataConfig; mode: 'add' | 'edit'; form: MasterDataRecord; lookups: Record<string, MasterDataRecord[]>; saving: boolean; onChange: (value: MasterDataRecord) => void; onClose: () => void; onSubmit: (event: FormEvent) => void }) {
  const { mt } = useManagementI18n()
  const fieldClass = 'h-9 rounded-lg border border-slate-200 bg-white px-2.5 text-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50'
  return <div className="fixed inset-0 z-50 grid place-items-center bg-slate-950/40 p-4 backdrop-blur-sm"><form onSubmit={onSubmit} className="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-xl bg-slate-50 shadow-2xl"><header className="sticky top-0 z-10 flex items-center justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 to-blue-50 px-5 py-3 text-slate-800"><div><p className="text-[10px] font-black uppercase tracking-wider text-blue-500">{mt(config.title)} · {mt('Master Data')}</p><h2 className="text-lg font-black">{mt(mode === 'add' ? `Add ${config.title}` : `Edit ${config.title}`)}</h2></div><button type="button" onClick={onClose} className="rounded-md p-1.5 text-slate-500 hover:bg-blue-100"><X size={18} /></button></header><div className="grid gap-4 p-5 sm:grid-cols-2">
    {config.fields.map((field) => <label key={field.key} className={`grid gap-1 ${field.wide ? 'sm:col-span-2' : ''}`}><span className="text-[10px] font-black uppercase tracking-wider text-slate-500">{mt(field.label)}</span>{field.type === 'checkbox' ? <span className="flex h-9 items-center gap-2 text-sm font-bold text-slate-700"><input className="accent-blue-500" type="checkbox" checked={Boolean(form[field.key])} onChange={(event) => onChange({ ...form, [field.key]: event.target.checked })} />{mt('Enabled')}</span> : field.type === 'textarea' ? <textarea required={field.required} maxLength={field.maxLength} rows={3} className={`${fieldClass} h-auto py-2`} value={String(form[field.key] ?? '')} onChange={(event) => onChange({ ...form, [field.key]: event.target.value })} /> : field.type === 'select' || field.lookupEndpoint ? <select required={field.required} className={fieldClass} value={String(form[field.key] ?? '')} onChange={(event) => onChange({ ...form, [field.key]: event.target.value })}><option value="">{mt('Select')} {mt(field.label)}</option>{field.lookupEndpoint ? lookups[field.lookupEndpoint]?.map((item) => <option key={String(item.id)} value={String(item.id)}>{recordLabel(item)}</option>) : field.options?.map((option) => <option key={option} value={option}>{mt(option)}</option>)}</select> : <input type={field.type === 'time' ? 'time' : field.type === 'datetime-local' ? 'datetime-local' : field.type === 'number' ? 'number' : 'text'} step={field.type === 'number' ? 'any' : undefined} required={field.required} maxLength={field.maxLength} className={fieldClass} value={String(form[field.key] ?? '')} onChange={(event) => onChange({ ...form, [field.key]: field.type === 'number' ? Number(event.target.value) : event.target.value })} />}</label>)}
  </div><footer className="sticky bottom-0 flex justify-end gap-2 border-t border-slate-200 bg-white px-5 py-3"><button type="button" onClick={onClose} className="h-9 rounded-lg border border-slate-200 px-4 text-sm font-bold text-slate-600">{mt('Cancel')}</button><button disabled={saving} type="submit" className="h-9 rounded-lg bg-blue-500 px-5 text-sm font-bold text-white hover:bg-blue-600 disabled:opacity-50">{mt(saving ? 'Saving…' : 'Save')}</button></footer></form></div>
}
