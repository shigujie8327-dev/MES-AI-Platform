import { Ban, Copy, Download, Filter, Pencil, Plus, RefreshCw, Search, X } from 'lucide-react'
import { useCallback, useEffect, useMemo, useRef, useState, type FormEvent, type ReactNode } from 'react'
import {
  createMachine, getMachineGridData, updateMachine, type MachineInput, type MachineLineOption,
  type MachineRecord, type WorkCenterOption,
} from '../../api/machines'
import { FilterSelect } from '../../components/management/FilterSelect'
import { GridActionButton } from '../../components/management/GridActionButton'
import { ManagementToolbar } from '../../components/management/ManagementToolbar'
import { MasterDataGrid, type GridColumn } from '../../components/management/MasterDataGrid'
import { RowStatusBadge } from '../../components/management/RowStatusBadge'
import { useManagementI18n } from '../../i18n/management'

const emptyInput: MachineInput = {
  productionLineId: '', workCenterId: null, code: '', name: '', model: '', serialNumber: '',
  status: 'Planned', isActive: true,
}

export function MachinesPage() {
  const { mt } = useManagementI18n()
  const [machines, setMachines] = useState<MachineRecord[]>([])
  const [productionLines, setProductionLines] = useState<MachineLineOption[]>([])
  const [workCenters, setWorkCenters] = useState<WorkCenterOption[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [modalMode, setModalMode] = useState<'add' | 'edit' | null>(null)
  const [form, setForm] = useState<MachineInput>(emptyInput)
  const [search, setSearch] = useState('')
  const [lineId, setLineId] = useState('')
  const [workCenterId, setWorkCenterId] = useState('')
  const [status, setStatus] = useState('')
  const [active, setActive] = useState('')
  const [pageSize, setPageSize] = useState(25)
  const searchRef = useRef<HTMLInputElement>(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const data = await getMachineGridData()
      setMachines(data.machines); setProductionLines(data.productionLines); setWorkCenters(data.workCenters)
      setSelectedId((current) => current && data.machines.some((machine) => machine.id === current) ? current : null)
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to load machines.') }
    finally { setLoading(false) }
  }, [])

  useEffect(() => { void load() }, [load])
  const selected = machines.find((machine) => machine.id === selectedId) ?? null
  const lineById = useMemo(() => new Map(productionLines.map((line) => [line.id, line])), [productionLines])
  const centerById = useMemo(() => new Map(workCenters.map((center) => [center.id, center])), [workCenters])
  const statuses = [...new Set(machines.map((machine) => machine.status).filter(Boolean))].sort()
  const visibleCenters = lineId ? workCenters.filter((center) => center.productionLineId === lineId) : workCenters
  const filtered = useMemo(() => machines.filter((machine) => {
    const needle = search.toLowerCase()
    const line = lineById.get(machine.productionLineId)
    const center = machine.workCenterId ? centerById.get(machine.workCenterId) : null
    const matchesSearch = !needle || [machine.code, machine.name, machine.model, machine.serialNumber, line?.name, center?.name]
      .some((value) => value?.toLowerCase().includes(needle))
    return matchesSearch && (!lineId || machine.productionLineId === lineId)
      && (!workCenterId || machine.workCenterId === workCenterId) && (!status || machine.status === status)
      && (!active || String(machine.isActive) === active)
  }).slice(0, pageSize), [machines, search, lineId, workCenterId, status, active, pageSize, lineById, centerById])

  const columns: GridColumn<MachineRecord>[] = [
    { key: 'code', label: 'Machine Code', width: '140px', render: (row) => <strong className="text-slate-800">{row.code}</strong> },
    { key: 'name', label: 'Machine Name', width: '190px', render: (row) => row.name },
    { key: 'line', label: 'Production Line', width: '180px', render: (row) => lineById.get(row.productionLineId)?.name ?? '—' },
    { key: 'center', label: 'Work Center', width: '170px', render: (row) => row.workCenterId ? centerById.get(row.workCenterId)?.name ?? '—' : '—' },
    { key: 'model', label: 'Model', width: '140px', render: (row) => row.model || '—' },
    { key: 'serial', label: 'Serial Number', width: '155px', render: (row) => row.serialNumber || '—' },
    { key: 'status', label: 'Status', width: '100px', render: (row) => <RowStatusBadge value={row.status} /> },
    { key: 'active', label: 'Active', width: '90px', render: (row) => <RowStatusBadge value={row.isActive ? 'Active' : 'Inactive'} /> },
    { key: 'modified', label: 'Modified At', width: '165px', render: (row) => new Date(row.updatedAt).toLocaleString() },
  ]

  const openAdd = () => { setForm({ ...emptyInput, productionLineId: productionLines[0]?.id ?? '' }); setModalMode('add') }
  const editInput = (machine: MachineRecord): MachineInput => {
    const { id: _id, updatedAt: _updatedAt, ...input } = machine
    void _id; void _updatedAt
    return input
  }
  const openEdit = () => { if (selected) { setForm(editInput(selected)); setModalMode('edit') } }
  const openCopy = () => {
    if (!selected) return
    const input = editInput(selected)
    setForm({ ...input, code: `${input.code.slice(0, 95)}-COPY`, name: `${input.name.slice(0, 195)} Copy`, serialNumber: '', status: 'Planned', isActive: true })
    setModalMode('add')
  }
  const submit = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setError(null)
    try {
      if (modalMode === 'edit' && selected) await updateMachine(selected.id, form)
      else await createMachine(form)
      setModalMode(null); await load()
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to save machine.') }
    finally { setSaving(false) }
  }
  const disable = async () => {
    if (!selected || !window.confirm(`Disable machine ${selected.code}?`)) return
    setError(null)
    try { await updateMachine(selected.id, { ...editInput(selected), status: 'Disabled', isActive: false }); await load() }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to disable machine.') }
  }
  const exportCsv = () => {
    const headers = ['Machine Code', 'Machine Name', 'Production Line', 'Work Center', 'Model', 'Serial Number', 'Status', 'Active', 'Modified At']
    const rows = filtered.map((machine) => [machine.code, machine.name, lineById.get(machine.productionLineId)?.name ?? '', machine.workCenterId ? centerById.get(machine.workCenterId)?.name ?? '' : '', machine.model ?? '', machine.serialNumber ?? '', machine.status, machine.isActive, machine.updatedAt])
    const csv = [headers, ...rows].map((row) => row.map((value) => `"${String(value).replaceAll('"', '""')}"`).join(',')).join('\n')
    const link = document.createElement('a'); link.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' })); link.download = 'machines.csv'; link.click(); URL.revokeObjectURL(link.href)
  }

  return <div className="space-y-3">
    <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-[0_8px_28px_rgba(15,23,42,0.06)]">
      <div className="flex items-end justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 via-white to-blue-50 px-5 pt-4">
        <div className="pb-4"><p className="text-[10px] font-black uppercase tracking-[.18em] text-blue-500">{mt('Master Data / Equipment Configuration')}</p><h1 className="mt-0.5 text-xl font-black text-slate-800">{mt('Machines')}</h1><p className="text-xs text-slate-500">{mt('Machine identity, assignment and operating status')}</p></div>
        <div className="rounded-t-lg border-x border-t border-blue-100 bg-blue-50 px-8 py-2 text-xs font-extrabold text-blue-700">{mt('Machines')}</div>
      </div>
      <div className="flex flex-wrap items-end gap-2.5 border-b border-slate-200 bg-slate-50/70 px-4 py-3">
        <label className="grid min-w-56 flex-1 gap-1"><span className="text-[9px] font-black uppercase tracking-wider text-slate-500">{mt('Search')}</span><span className="relative"><Search className="absolute left-2.5 top-2 text-slate-400" size={14} /><input ref={searchRef} value={search} onChange={(event) => setSearch(event.target.value)} placeholder={mt('Code, name, model, serial number…')} className="h-8 w-full rounded-lg border border-slate-200 bg-white pl-8 pr-2 text-xs text-slate-700 shadow-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50" /></span></label>
        <FilterSelect label="Production Line" value={lineId} onChange={(event) => { setLineId(event.target.value); setWorkCenterId('') }}><option value="">All lines</option>{productionLines.map((line) => <option key={line.id} value={line.id}>{line.code} · {line.name}</option>)}</FilterSelect>
        <FilterSelect label="Work Center" value={workCenterId} onChange={(event) => setWorkCenterId(event.target.value)}><option value="">All work centers</option>{visibleCenters.map((center) => <option key={center.id} value={center.id}>{center.code} · {center.name}</option>)}</FilterSelect>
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
        <GridActionButton icon={Ban} label="Disable" tone="danger" disabled={!selected || !selected.isActive} onClick={() => void disable()} />
        <GridActionButton icon={Download} label="Export" onClick={exportCsv} />
      </ManagementToolbar>
      <div className="flex items-center justify-between border-b border-slate-200 bg-white px-4 py-2 text-[10px] font-semibold text-slate-500"><span>{filtered.length} / {machines.length} {mt('machines')} · {selected ? `${mt('Selected')} ${selected.code}` : mt('No row selected')}</span><span>{mt('Single selection mode')}</span></div>
      <MasterDataGrid rows={filtered} columns={columns} selectedId={selectedId} onSelect={(row) => setSelectedId(row.id === selectedId ? null : row.id)} loading={loading} error={error} entityName="machines" />
    </div>
    {modalMode && <MachineModal mode={modalMode} form={form} productionLines={productionLines} workCenters={workCenters} saving={saving} onChange={setForm} onClose={() => setModalMode(null)} onSubmit={submit} />}
  </div>
}

function MachineModal({ mode, form, productionLines, workCenters, saving, onChange, onClose, onSubmit }: {
  mode: 'add' | 'edit'; form: MachineInput; productionLines: MachineLineOption[]; workCenters: WorkCenterOption[]; saving: boolean
  onChange: (value: MachineInput) => void; onClose: () => void; onSubmit: (event: FormEvent) => void
}) {
  const { mt } = useManagementI18n()
  const fieldClass = 'h-9 rounded-lg border border-slate-200 bg-white px-2.5 text-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50'
  const update = (key: keyof MachineInput, value: string | boolean | null) => onChange({ ...form, [key]: value })
  const lineCenters = workCenters.filter((center) => center.productionLineId === form.productionLineId)
  return <div className="fixed inset-0 z-50 grid place-items-center bg-slate-950/40 p-4 backdrop-blur-sm">
    <form onSubmit={onSubmit} className="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-xl bg-slate-50 shadow-2xl">
      <header className="sticky top-0 z-10 flex items-center justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 to-blue-50 px-5 py-3 text-slate-800"><div><p className="text-[10px] font-black uppercase tracking-wider text-blue-500">{mt('Machine Master Data')}</p><h2 className="text-lg font-black">{mt(mode === 'add' ? 'Add Machine' : 'Edit Machine')}</h2></div><button type="button" onClick={onClose} className="rounded-md p-1.5 text-slate-500 hover:bg-blue-100"><X size={18} /></button></header>
      <div className="grid gap-4 p-5 sm:grid-cols-2">
        <FormField label="Machine Code"><input required maxLength={100} className={fieldClass} value={form.code} onChange={(event) => update('code', event.target.value)} /></FormField>
        <FormField label="Machine Name"><input required maxLength={200} className={fieldClass} value={form.name} onChange={(event) => update('name', event.target.value)} /></FormField>
        <FormField label="Production Line"><select required className={fieldClass} value={form.productionLineId} onChange={(event) => onChange({ ...form, productionLineId: event.target.value, workCenterId: null })}><option value="">{mt('Select production line')}</option>{productionLines.map((line) => <option key={line.id} value={line.id}>{line.code} · {line.name}</option>)}</select></FormField>
        <FormField label="Work Center"><select className={fieldClass} value={form.workCenterId ?? ''} onChange={(event) => update('workCenterId', event.target.value || null)}><option value="">{mt('No work center')}</option>{lineCenters.map((center) => <option key={center.id} value={center.id}>{center.code} · {center.name}</option>)}</select></FormField>
        <FormField label="Model"><input maxLength={100} className={fieldClass} value={form.model ?? ''} onChange={(event) => update('model', event.target.value)} /></FormField>
        <FormField label="Serial Number"><input maxLength={100} className={fieldClass} value={form.serialNumber ?? ''} onChange={(event) => update('serialNumber', event.target.value)} /></FormField>
        <FormField label="Status"><select className={fieldClass} value={form.status} onChange={(event) => update('status', event.target.value)}>{['Planned', 'Running', 'Idle', 'Maintenance', 'Disabled'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <label className="flex items-end gap-2 pb-2 text-sm font-bold text-slate-700"><input className="accent-blue-500" type="checkbox" checked={form.isActive} onChange={(event) => update('isActive', event.target.checked)} />{mt('Active machine')}</label>
      </div>
      <footer className="sticky bottom-0 flex justify-end gap-2 border-t border-slate-200 bg-white px-5 py-3"><button type="button" onClick={onClose} className="h-9 rounded-lg border border-slate-200 px-4 text-sm font-bold text-slate-600">{mt('Cancel')}</button><button disabled={saving} type="submit" className="h-9 rounded-lg bg-blue-500 px-5 text-sm font-bold text-white hover:bg-blue-600 disabled:opacity-50">{mt(saving ? 'Saving…' : 'Save')}</button></footer>
    </form>
  </div>
}

function FormField({ label, children }: { label: string; children: ReactNode }) {
  const { mt } = useManagementI18n()
  return <label className="grid gap-1"><span className="text-[10px] font-black uppercase tracking-wider text-slate-500">{mt(label)}</span>{children}</label>
}
