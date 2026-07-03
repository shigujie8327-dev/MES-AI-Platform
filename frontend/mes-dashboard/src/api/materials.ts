import axios from 'axios'

const api = axios.create({ baseURL: '/api', timeout: 10_000 })

export interface MaterialRecord {
  id: string
  code: string
  name: string
  description: string | null
  uom: string
  materialType: string
  isActive: boolean
  updatedAt: string
}

export type MaterialInput = Omit<MaterialRecord, 'id' | 'updatedAt'>

export async function getMaterials() {
  return (await api.get<MaterialRecord[]>('/materials/')).data
}

export async function createMaterial(input: MaterialInput) {
  return (await api.post<MaterialRecord>('/materials/', input)).data
}

export async function updateMaterial(id: string, input: MaterialInput) {
  return (await api.put<MaterialRecord>(`/materials/${id}`, input)).data
}
