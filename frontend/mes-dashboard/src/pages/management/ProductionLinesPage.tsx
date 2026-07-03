import { Copy, Download, Filter, Pencil, Plus, RefreshCw, Search, Trash2, X } from 'lucide-react'
import { useCallback, useEffect, useMemo, useRef, useState, type FormEvent, type ReactNode } from 'react'
import {
  createProductionLine, deleteProductionLine, getProductionLineGridData,
  updateProductionLine, type PlantRecord, type ProductionLineInput, type ProductionLineRecord,
  type RelatedAsset,
} from '../../api/productionLines'
import { FilterSelect } from '../../components/management/FilterSelect'
import { GridActionButton } from '../../components/management/GridActionButton'
import { ManagementToolbar } from '../../components/management/ManagementToolbar'
import { MasterDataGrid, type GridColumn } from '../../components/management/MasterDataGrid'
import { RowStatusBadge } from '../../components/management/RowStatusBadge'
import { useManagementI18n } from '../../i18n/management'

const emptyInput: ProductionLineInput = {
  plantId: '', code: '', shortName: '', name: '', description: '', processType: 'By PLC',
  lineType: 'Welding / Assembly', area: '', lineGroup: '', intervalMode: 'Hour',
  currentStatus: 'Planned', isActive: true,
}

export function ProductionLinesPage() {
  const { mt } = useManagementI18n()
  const [lines, setLines] = useState<ProductionLineRecord[]>([])
  const [plants, setPlants] = useState<PlantRecord[]>([])
  const [machines, setMachines] = useState<RelatedAsset[]>([])
  const [workCenters, setWorkCenters] = useState<RelatedAsset[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [modalMode, setModalMode] = useState<'add' | 'edit' | null>(null)
  const [form, setForm] = useState<ProductionLineInput>(emptyInput)
  const [search, setSearch] = useState('')
  const [lineType, setLineType] = useState('')
  const [plantId, setPlantId] = useState('')
  const [area, setArea] = useState('')
  const [status, setStatus] = useState('')
  const [active, setActive] = useState('')
  const [pageSize, setPageSize] = useState(25)
  const searchRef = useRef<HTMLInputElement>(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const data = await getProductionLineGridData()
      setLines(data.lines); setPlants(data.plants); setMachines(data.machines); setWorkCenters(data.workCenters)
      setSelectedId((current) => current && data.lines.some((line) => line.id === current) ? current : null)
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to load production lines.') }
    finally { setLoading(false) }
  }, [])

  useEffect(() => { void load() }, [load])
  const selected = lines.find((line) => line.id === selectedId) ?? null
  const plantById = useMemo(() => new Map(plants.map((plant) => [plant.id, plant])), [plants])
  const machineCounts = useMemo(() => countByLine(machines), [machines])
  const workCenterCounts = useMemo(() => countByLine(workCenters), [workCenters])
  const lineTypes = unique(lines.map((line) => line.lineType))
  const areas = unique(lines.map((line) => line.area))
  const statuses = unique(lines.map((line) => line.currentStatus))

  const filtered = useMemo(() => lines.filter((line) => {
    const needle = search.toLowerCase()
    const matchesSearch = !needle || [line.code, line.shortName, line.name, line.description, line.processType, line.lineType, line.area, line.lineGroup].some((value) => value?.toLowerCase().includes(needle))
    return matchesSearch && (!lineType || line.lineType === lineType) && (!plantId || line.plantId === plantId)
      && (!area || line.area === area) && (!status || line.currentStatus === status)
      && (!active || String(line.isActive) === active)
  }).slice(0, pageSize), [lines, search, lineType, plantId, area, status, active, pageSize])

  const columns: GridColumn<ProductionLineRecord>[] = [
    { key: 'processType', label: 'Process Type', width: '110px', render: (row) => row.processType || '—' },
    { key: 'lineType', label: 'Line Type', width: '145px', render: (row) => row.lineType || '—' },
    { key: 'code', label: 'Line Code', width: '120px', render: (row) => <strong className="text-slate-900">{row.code}</strong> },
    { key: 'shortName', label: 'Short Name', width: '130px', render: (row) => row.shortName || '—' },
    { key: 'name', label: 'Description', width: '190px', render: (row) => row.name },
    { key: 'plant', label: 'Plant', width: '130px', render: (row) => plantById.get(row.plantId)?.name ?? row.plantId.slice(0, 8) },
    { key: 'area', label: 'Area', width: '110px', render: (row) => row.area || '—' },
    { key: 'group', label: 'Group', width: '90px', render: (row) => row.lineGroup || '—' },
    { key: 'intervalMode', label: 'Interval Mode', width: '105px', render: (row) => row.intervalMode || '—' },
    { key: 'status', label: 'Status', width: '90px', render: (row) => <RowStatusBadge value={row.currentStatus} /> },
    { key: 'machineCount', label: 'Machine Count', width: '100px', render: (row) => machineCounts.get(row.id) ?? 0 },
    { key: 'workCenterCount', label: 'Work Center Count', width: '120px', render: (row) => workCenterCounts.get(row.id) ?? 0 },
    { key: 'routing', label: 'Routing', width: '90px', render: () => '—' },
    { key: 'validation', label: 'Validation', width: '90px', render: () => <span className="font-bold text-emerald-700">Valid</span> },
    { key: 'dashboard', label: 'Dashboard Layout', width: '120px', render: () => 'Default' },
    { key: 'active', label: 'Active', width: '75px', render: (row) => <RowStatusBadge value={row.isActive ? 'Active' : 'Inactive'} /> },
    { key: 'modified', label: 'Modified At', width: '155px', render: (row) => new Date(row.updatedAt).toLocaleString() },
  ]

  const openAdd = () => { setForm({ ...emptyInput, plantId: plants[0]?.id ?? '' }); setModalMode('add') }
  const openEdit = () => {
    if (!selected) return
    const { id: _id, updatedAt: _updatedAt, ...input } = selected
    void _id; void _updatedAt
    setForm(input); setModalMode('edit')
  }
  const openCopy = () => {
    if (!selected) return
    const { id: _id, updatedAt: _updatedAt, ...input } = selected
    void _id; void _updatedAt
    setForm({
      ...input,
      code: `${input.code.slice(0, 95)}-COPY`,
      shortName: `${(input.shortName || input.name).slice(0, 95)} Copy`,
      name: `${input.name.slice(0, 195)} Copy`,
      currentStatus: 'Planned',
    })
    setModalMode('add')
  }
  const submit = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setError(null)
    try {
      if (modalMode === 'edit' && selected) await updateProductionLine(selected.id, form)
      else await createProductionLine(form)
      setModalMode(null); await load()
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to save production line.') }
    finally { setSaving(false) }
  }
  const remove = async () => {
    if (!selected || !window.confirm(`Delete production line ${selected.code}?`)) return
    setError(null)
    try { await deleteProductionLine(selected.id); setSelectedId(null); await load() }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to delete production line.') }
  }
  const exportCsv = () => {
    const headers = ['Process Type', 'Line Type', 'Line Code', 'Short Name', 'Name', 'Plant', 'Area', 'Status', 'Active', 'Modified At']
    const rows = filtered.map((line) => [line.processType, line.lineType, line.code, line.shortName, line.name, plantById.get(line.plantId)?.name ?? '', line.area, line.currentStatus, line.isActive, line.updatedAt])
    const csv = [headers, ...rows].map((row) => row.map((value) => `"${String(value).replaceAll('"', '""')}"`).join(',')).join('\n')
    const link = document.createElement('a'); link.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' })); link.download = 'production-lines.csv'; link.click(); URL.revokeObjectURL(link.href)
  }

  return <div className="space-y-3">
    <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-[0_8px_28px_rgba(15,23,42,0.06)]">
      <div className="flex items-end justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 via-white to-blue-50 px-5 pt-4">
        <div className="pb-4"><p className="text-[10px] font-black uppercase tracking-[.18em] text-blue-500">{mt('Master Data / Line Configuration')}</p><h1 className="mt-0.5 text-xl font-black text-slate-800">{mt('Production Lines')}</h1><p className="text-xs text-slate-500">{mt('Line configuration, routing and shopfloor setup')}</p></div>
        <div className="rounded-t-lg border-x border-t border-blue-100 bg-blue-50 px-8 py-2 text-xs font-extrabold text-blue-700">{mt('Production Lines')}</div>
      </div>
      <div className="flex flex-wrap items-end gap-2.5 border-b border-slate-200 bg-slate-50/70 px-4 py-3">
        <label className="grid min-w-56 flex-1 gap-1"><span className="text-[9px] font-black uppercase tracking-wider text-slate-500">{mt('Search')}</span><span className="relative"><Search className="absolute left-2.5 top-2 text-slate-400" size={14} /><input ref={searchRef} value={search} onChange={(event) => setSearch(event.target.value)} placeholder={mt('Code, name, description…')} className="h-8 w-full rounded-lg border border-slate-200 bg-white pl-8 pr-2 text-xs text-slate-700 shadow-sm outline-none transition focus:border-blue-300 focus:ring-2 focus:ring-blue-50" /></span></label>
        <FilterSelect label="Line Type" value={lineType} onChange={(event) => setLineType(event.target.value)}><option value="">All types</option>{lineTypes.map((value) => <option key={value}>{value}</option>)}</FilterSelect>
        <FilterSelect label="Plant / Area" value={plantId} onChange={(event) => setPlantId(event.target.value)}><option value="">All plants</option>{plants.map((plant) => <option key={plant.id} value={plant.id}>{plant.name}</option>)}</FilterSelect>
        <FilterSelect label="Area" value={area} onChange={(event) => setArea(event.target.value)}><option value="">All areas</option>{areas.map((value) => <option key={value}>{value}</option>)}</FilterSelect>
        <FilterSelect label="Status" value={status} onChange={(event) => setStatus(event.target.value)}><option value="">All statuses</option>{statuses.map((value) => <option key={value}>{value}</option>)}</FilterSelect>
        <FilterSelect label="Active" value={active} onChange={(event) => setActive(event.target.value)}><option value="">All</option><option value="true">Active</option><option value="false">Inactive</option></FilterSelect>
        <FilterSelect label="Page Size" value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))} className="min-w-20"><option>25</option><option>50</option><option>100</option><option>200</option></FilterSelect>
      </div>
      <ManagementToolbar>
        <GridActionButton icon={Filter} label="Filter" onClick={() => searchRef.current?.focus()} />
        <GridActionButton icon={RefreshCw} label="Refresh" onClick={() => void load()} />
        <GridActionButton icon={Plus} label="Add" tone="primary" onClick={openAdd} />
        <GridActionButton icon={Pencil} label="Edit" disabled={!selected} onClick={openEdit} />
        <GridActionButton icon={Copy} label="Copy" disabled={!selected} onClick={openCopy} />
        <GridActionButton icon={Trash2} label="Delete" tone="danger" disabled={!selected} onClick={() => void remove()} />
        <GridActionButton icon={Download} label="Export" onClick={exportCsv} />
      </ManagementToolbar>
      <div className="flex items-center justify-between border-b border-slate-200 bg-white px-4 py-2 text-[10px] font-semibold text-slate-500"><span>{filtered.length} / {lines.length} {mt('production lines')} · {selected ? `${mt('Selected')} ${selected.code}` : mt('No row selected')}</span><span>{mt('Single selection mode')}</span></div>
      <MasterDataGrid rows={filtered} columns={columns} selectedId={selectedId} onSelect={(row) => setSelectedId(row.id === selectedId ? null : row.id)} loading={loading} error={error} entityName="production lines" />
    </div>
    {modalMode && <ProductionLineModal mode={modalMode} form={form} plants={plants} saving={saving} onChange={setForm} onClose={() => setModalMode(null)} onSubmit={submit} />}
  </div>
}

function countByLine(items: RelatedAsset[]) {
  const counts = new Map<string, number>()
  items.forEach((item) => counts.set(item.productionLineId, (counts.get(item.productionLineId) ?? 0) + 1))
  return counts
}

function unique(values: string[]) { return [...new Set(values.filter(Boolean))].sort() }

function ProductionLineModal({ mode, form, plants, saving, onChange, onClose, onSubmit }: {
  mode: 'add' | 'edit'; form: ProductionLineInput; plants: PlantRecord[]; saving: boolean
  onChange: (value: ProductionLineInput) => void; onClose: () => void; onSubmit: (event: FormEvent) => void
}) {
  const { mt } = useManagementI18n()
  const fieldClass = 'h-9 rounded-lg border border-slate-200 bg-white px-2.5 text-sm outline-none transition focus:border-blue-300 focus:ring-2 focus:ring-blue-50'
  const update = (key: keyof ProductionLineInput, value: string | boolean) => onChange({ ...form, [key]: value })
  return <div className="fixed inset-0 z-50 grid place-items-center bg-slate-950/50 p-4 backdrop-blur-sm">
    <form id="production-line-form" onSubmit={onSubmit} className="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-xl bg-slate-100 shadow-2xl">
      <header className="sticky top-0 z-10 flex items-center justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 to-blue-50 px-5 py-3 text-slate-800"><div><p className="text-[10px] font-black uppercase tracking-wider text-blue-500">{mt('Production Line Master Data')}</p><h2 className="text-lg font-black">{mt(mode === 'add' ? 'Add Production Line' : 'Edit Production Line')}</h2></div><button type="button" onClick={onClose} className="rounded-md p-1.5 text-slate-500 hover:bg-blue-100 hover:text-blue-700"><X size={18} /></button></header>
      <div className="grid gap-4 p-5 sm:grid-cols-2">
        <FormField label="Line Code"><input required maxLength={100} className={fieldClass} value={form.code} onChange={(event) => update('code', event.target.value)} /></FormField>
        <FormField label="Short Name"><input required maxLength={100} className={fieldClass} value={form.shortName} onChange={(event) => update('shortName', event.target.value)} /></FormField>
        <FormField label="Name"><input required maxLength={200} className={fieldClass} value={form.name} onChange={(event) => update('name', event.target.value)} /></FormField>
        <FormField label="Plant"><select required className={fieldClass} value={form.plantId} onChange={(event) => update('plantId', event.target.value)}><option value="">{mt('Select plant')}</option>{plants.map((plant) => <option key={plant.id} value={plant.id}>{plant.code} · {plant.name}</option>)}</select></FormField>
        <FormField label="Process Type"><select className={fieldClass} value={form.processType} onChange={(event) => update('processType', event.target.value)}>{['By PLC', 'By Mobile', 'Manual'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Line Type"><select className={fieldClass} value={form.lineType} onChange={(event) => update('lineType', event.target.value)}>{['Welding / Assembly', 'Assembly', 'Machining', 'Painting', 'Packaging'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Area"><input required maxLength={100} className={fieldClass} value={form.area} onChange={(event) => update('area', event.target.value)} /></FormField>
        <FormField label="Group"><input maxLength={100} className={fieldClass} value={form.lineGroup} onChange={(event) => update('lineGroup', event.target.value)} /></FormField>
        <FormField label="Status"><select className={fieldClass} value={form.currentStatus} onChange={(event) => update('currentStatus', event.target.value)}>{['Planned', 'Running', 'Stopped', 'Retired'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Interval Mode"><select className={fieldClass} value={form.intervalMode} onChange={(event) => update('intervalMode', event.target.value)}>{['Hour', 'Shift', 'Day'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Description" wide><textarea maxLength={500} rows={3} className={`${fieldClass} h-auto py-2`} value={form.description ?? ''} onChange={(event) => update('description', event.target.value)} /></FormField>
        <label className="flex items-center gap-2 text-sm font-bold text-slate-700"><input type="checkbox" checked={form.isActive} onChange={(event) => update('isActive', event.target.checked)} />{mt('Active production line')}</label>
      </div>
      <footer className="sticky bottom-0 flex justify-end gap-2 border-t border-slate-200 bg-white px-5 py-3"><button type="button" onClick={onClose} className="h-9 rounded-lg border border-slate-200 px-4 text-sm font-bold text-slate-600 hover:bg-slate-50">{mt('Cancel')}</button><button disabled={saving} type="submit" className="h-9 rounded-lg bg-blue-500 px-5 text-sm font-bold text-white shadow-sm hover:bg-blue-600 disabled:opacity-50">{mt(saving ? 'Saving…' : 'Save')}</button></footer>
    </form>
  </div>
}

function FormField({ label, wide = false, children }: { label: string; wide?: boolean; children: ReactNode }) {
  const { mt } = useManagementI18n()
  return <label className={`grid gap-1 ${wide ? 'sm:col-span-2' : ''}`}><span className="text-[10px] font-black uppercase tracking-wider text-slate-500">{mt(label)}</span>{children}</label>
}
