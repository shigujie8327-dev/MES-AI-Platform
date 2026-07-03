import { Ban, Copy, Download, Filter, Pencil, Plus, RefreshCw, Search, X } from 'lucide-react'
import { useCallback, useEffect, useMemo, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { createMaterial, getMaterials, updateMaterial, type MaterialInput, type MaterialRecord } from '../../api/materials'
import { FilterSelect } from '../../components/management/FilterSelect'
import { GridActionButton } from '../../components/management/GridActionButton'
import { ManagementToolbar } from '../../components/management/ManagementToolbar'
import { MasterDataGrid, type GridColumn } from '../../components/management/MasterDataGrid'
import { RowStatusBadge } from '../../components/management/RowStatusBadge'
import { useManagementI18n } from '../../i18n/management'

const emptyInput: MaterialInput = {
  code: '', name: '', description: '', uom: 'PC', materialType: 'Finished Good', isActive: true,
}

export function MaterialsPage() {
  const { mt } = useManagementI18n()
  const [materials, setMaterials] = useState<MaterialRecord[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [modalMode, setModalMode] = useState<'add' | 'edit' | null>(null)
  const [form, setForm] = useState<MaterialInput>(emptyInput)
  const [search, setSearch] = useState('')
  const [materialType, setMaterialType] = useState('')
  const [uom, setUom] = useState('')
  const [active, setActive] = useState('')
  const [pageSize, setPageSize] = useState(25)
  const searchRef = useRef<HTMLInputElement>(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const records = await getMaterials()
      setMaterials(records)
      setSelectedId((current) => current && records.some((material) => material.id === current) ? current : null)
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to load materials.') }
    finally { setLoading(false) }
  }, [])

  useEffect(() => { void load() }, [load])
  const selected = materials.find((material) => material.id === selectedId) ?? null
  const materialTypes = [...new Set(materials.map((material) => material.materialType).filter(Boolean))].sort()
  const uoms = [...new Set(materials.map((material) => material.uom).filter(Boolean))].sort()
  const filtered = useMemo(() => materials.filter((material) => {
    const needle = search.toLowerCase()
    const matchesSearch = !needle || [material.code, material.name, material.description]
      .some((value) => value?.toLowerCase().includes(needle))
    return matchesSearch && (!materialType || material.materialType === materialType)
      && (!uom || material.uom === uom) && (!active || String(material.isActive) === active)
  }).slice(0, pageSize), [materials, search, materialType, uom, active, pageSize])

  const columns: GridColumn<MaterialRecord>[] = [
    { key: 'code', label: 'Material Number', width: '155px', render: (row) => <strong className="text-slate-800">{row.code}</strong> },
    { key: 'name', label: 'Material Name', width: '210px', render: (row) => row.name },
    { key: 'description', label: 'Description', width: '280px', render: (row) => row.description || '—' },
    { key: 'type', label: 'Material Type', width: '140px', render: (row) => row.materialType },
    { key: 'uom', label: 'UOM', width: '90px', render: (row) => <span className="font-bold text-slate-700">{row.uom}</span> },
    { key: 'active', label: 'Active', width: '90px', render: (row) => <RowStatusBadge value={row.isActive ? 'Active' : 'Inactive'} /> },
    { key: 'modified', label: 'Modified At', width: '165px', render: (row) => new Date(row.updatedAt).toLocaleString() },
  ]

  const inputFrom = (material: MaterialRecord): MaterialInput => {
    const { id: _id, updatedAt: _updatedAt, ...input } = material
    void _id; void _updatedAt
    return input
  }
  const openAdd = () => { setForm({ ...emptyInput }); setModalMode('add') }
  const openEdit = () => { if (selected) { setForm(inputFrom(selected)); setModalMode('edit') } }
  const openCopy = () => {
    if (!selected) return
    const input = inputFrom(selected)
    setForm({ ...input, code: `${input.code.slice(0, 95)}-COPY`, name: `${input.name.slice(0, 195)} Copy`, isActive: true })
    setModalMode('add')
  }
  const submit = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setError(null)
    try {
      if (modalMode === 'edit' && selected) await updateMaterial(selected.id, form)
      else await createMaterial(form)
      setModalMode(null); await load()
    } catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to save material.') }
    finally { setSaving(false) }
  }
  const disable = async () => {
    if (!selected || !window.confirm(`Disable material ${selected.code}?`)) return
    setError(null)
    try { await updateMaterial(selected.id, { ...inputFrom(selected), isActive: false }); await load() }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'Unable to disable material.') }
  }
  const exportCsv = () => {
    const headers = ['Material Number', 'Material Name', 'Description', 'Material Type', 'UOM', 'Active', 'Modified At']
    const rows = filtered.map((material) => [material.code, material.name, material.description ?? '', material.materialType, material.uom, material.isActive, material.updatedAt])
    const csv = [headers, ...rows].map((row) => row.map((value) => `"${String(value).replaceAll('"', '""')}"`).join(',')).join('\n')
    const link = document.createElement('a'); link.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' })); link.download = 'materials.csv'; link.click(); URL.revokeObjectURL(link.href)
  }

  return <div className="space-y-3">
    <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-[0_8px_28px_rgba(15,23,42,0.06)]">
      <div className="flex items-end justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 via-white to-blue-50 px-5 pt-4">
        <div className="pb-4"><p className="text-[10px] font-black uppercase tracking-[.18em] text-blue-500">{mt('Master Data / Material Configuration')}</p><h1 className="mt-0.5 text-xl font-black text-slate-800">{mt('Materials')}</h1><p className="text-xs text-slate-500">{mt('Material master data, units of measure and production material setup')}</p></div>
        <div className="rounded-t-lg border-x border-t border-blue-100 bg-blue-50 px-8 py-2 text-xs font-extrabold text-blue-700">{mt('Materials')}</div>
      </div>
      <div className="flex flex-wrap items-end gap-2.5 border-b border-slate-200 bg-slate-50/70 px-4 py-3">
        <label className="grid min-w-64 flex-1 gap-1"><span className="text-[9px] font-black uppercase tracking-wider text-slate-500">{mt('Search')}</span><span className="relative"><Search className="absolute left-2.5 top-2 text-slate-400" size={14} /><input ref={searchRef} value={search} onChange={(event) => setSearch(event.target.value)} placeholder={mt('Material number, name, description…')} className="h-8 w-full rounded-lg border border-slate-200 bg-white pl-8 pr-2 text-xs text-slate-700 shadow-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50" /></span></label>
        <FilterSelect label="Material Type" value={materialType} onChange={(event) => setMaterialType(event.target.value)}><option value="">All types</option>{materialTypes.map((value) => <option key={value}>{value}</option>)}</FilterSelect>
        <FilterSelect label="UOM" value={uom} onChange={(event) => setUom(event.target.value)}><option value="">All units</option>{uoms.map((value) => <option key={value}>{value}</option>)}</FilterSelect>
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
      <div className="flex items-center justify-between border-b border-slate-200 bg-white px-4 py-2 text-[10px] font-semibold text-slate-500"><span>{filtered.length} / {materials.length} {mt('materials')} · {selected ? `${mt('Selected')} ${selected.code}` : mt('No row selected')}</span><span>{mt('Single selection mode')}</span></div>
      <MasterDataGrid rows={filtered} columns={columns} selectedId={selectedId} onSelect={(row) => setSelectedId(row.id === selectedId ? null : row.id)} loading={loading} error={error} entityName="materials" />
    </div>
    {modalMode && <MaterialModal mode={modalMode} form={form} saving={saving} onChange={setForm} onClose={() => setModalMode(null)} onSubmit={submit} />}
  </div>
}

function MaterialModal({ mode, form, saving, onChange, onClose, onSubmit }: {
  mode: 'add' | 'edit'; form: MaterialInput; saving: boolean; onChange: (value: MaterialInput) => void
  onClose: () => void; onSubmit: (event: FormEvent) => void
}) {
  const { mt } = useManagementI18n()
  const fieldClass = 'h-9 rounded-lg border border-slate-200 bg-white px-2.5 text-sm outline-none focus:border-blue-300 focus:ring-2 focus:ring-blue-50'
  const update = (key: keyof MaterialInput, value: string | boolean) => onChange({ ...form, [key]: value })
  return <div className="fixed inset-0 z-50 grid place-items-center bg-slate-950/40 p-4 backdrop-blur-sm">
    <form onSubmit={onSubmit} className="max-h-[90vh] w-full max-w-3xl overflow-y-auto rounded-xl bg-slate-50 shadow-2xl">
      <header className="sticky top-0 z-10 flex items-center justify-between border-b border-blue-100 bg-gradient-to-r from-slate-50 to-blue-50 px-5 py-3 text-slate-800"><div><p className="text-[10px] font-black uppercase tracking-wider text-blue-500">{mt('Material Master Data')}</p><h2 className="text-lg font-black">{mt(mode === 'add' ? 'Add Material' : 'Edit Material')}</h2></div><button type="button" onClick={onClose} className="rounded-md p-1.5 text-slate-500 hover:bg-blue-100"><X size={18} /></button></header>
      <div className="grid gap-4 p-5 sm:grid-cols-2">
        <FormField label="Material Number"><input required maxLength={100} className={fieldClass} value={form.code} onChange={(event) => update('code', event.target.value)} /></FormField>
        <FormField label="Material Name"><input required maxLength={200} className={fieldClass} value={form.name} onChange={(event) => update('name', event.target.value)} /></FormField>
        <FormField label="UOM"><select required className={fieldClass} value={form.uom} onChange={(event) => update('uom', event.target.value)}>{['PC', 'KG', 'G', 'M', 'L', 'SET', 'BOX'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Material Type"><select required className={fieldClass} value={form.materialType} onChange={(event) => update('materialType', event.target.value)}>{['Finished Good', 'Semi-Finished', 'Raw Material', 'Packaging', 'Consumable'].map((value) => <option key={value} value={value}>{mt(value)}</option>)}</select></FormField>
        <FormField label="Description" wide><textarea maxLength={500} rows={4} className={`${fieldClass} h-auto py-2`} value={form.description ?? ''} onChange={(event) => update('description', event.target.value)} /></FormField>
        <label className="flex items-center gap-2 text-sm font-bold text-slate-700"><input className="accent-blue-500" type="checkbox" checked={form.isActive} onChange={(event) => update('isActive', event.target.checked)} />{mt('Active material')}</label>
      </div>
      <footer className="sticky bottom-0 flex justify-end gap-2 border-t border-slate-200 bg-white px-5 py-3"><button type="button" onClick={onClose} className="h-9 rounded-lg border border-slate-200 px-4 text-sm font-bold text-slate-600">{mt('Cancel')}</button><button disabled={saving} type="submit" className="h-9 rounded-lg bg-blue-500 px-5 text-sm font-bold text-white hover:bg-blue-600 disabled:opacity-50">{mt(saving ? 'Saving…' : 'Save')}</button></footer>
    </form>
  </div>
}

function FormField({ label, wide = false, children }: { label: string; wide?: boolean; children: ReactNode }) {
  const { mt } = useManagementI18n()
  return <label className={`grid gap-1 ${wide ? 'sm:col-span-2' : ''}`}><span className="text-[10px] font-black uppercase tracking-wider text-slate-500">{mt(label)}</span>{children}</label>
}
