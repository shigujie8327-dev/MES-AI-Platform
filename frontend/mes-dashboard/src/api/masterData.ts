import axios from 'axios'

const api = axios.create({ baseURL: '/api', timeout: 10_000 })

export type MasterDataRecord = Record<string, unknown> & { id?: string; updatedAt?: string; isActive?: boolean }

export async function getMasterData(endpoint: string): Promise<MasterDataRecord[]> {
  const response = await api.get<MasterDataRecord[]>(endpoint)
  return response.data
}

export async function createMasterData(endpoint: string, input: MasterDataRecord) {
  return (await api.post<MasterDataRecord>(endpoint, input)).data
}

export async function updateMasterData(endpoint: string, id: string, input: MasterDataRecord) {
  return (await api.put<MasterDataRecord>(`${endpoint}/${id}`, input)).data
}

export async function deleteMasterData(endpoint: string, id: string) {
  await api.delete(`${endpoint}/${id}`)
}

export async function recalculateProductionRun(productionRunId: string): Promise<{ message?: string }> {
  return (await api.post<{ message?: string }>('/dashboard/recalculate', { productionRunId })).data
}
