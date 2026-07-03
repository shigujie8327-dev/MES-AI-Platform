import axios from 'axios'

const api = axios.create({ baseURL: '/api', timeout: 10_000 })

export interface ProductionLineRecord {
  id: string
  plantId: string
  code: string
  shortName: string
  name: string
  description: string | null
  processType: string
  lineType: string
  area: string
  lineGroup: string
  intervalMode: string
  currentStatus: string
  isActive: boolean
  updatedAt: string
}

export interface PlantRecord { id: string; code: string; name: string }
export interface RelatedAsset { id: string; productionLineId: string }
export type ProductionLineInput = Omit<ProductionLineRecord, 'id' | 'updatedAt'>

export async function getProductionLineGridData() {
  const [lines, plants, machines, workCenters] = await Promise.all([
    api.get<ProductionLineRecord[]>('/production-lines/'), api.get<PlantRecord[]>('/plants/'),
    api.get<RelatedAsset[]>('/machines/'), api.get<RelatedAsset[]>('/work-centers/'),
  ])
  return { lines: lines.data, plants: plants.data, machines: machines.data, workCenters: workCenters.data }
}

export async function createProductionLine(input: ProductionLineInput) {
  return (await api.post<ProductionLineRecord>('/production-lines/', input)).data
}

export async function updateProductionLine(id: string, input: ProductionLineInput) {
  return (await api.put<ProductionLineRecord>(`/production-lines/${id}`, input)).data
}

export async function deleteProductionLine(id: string) {
  await api.delete(`/production-lines/${id}`)
}
