import axios from 'axios'

const api = axios.create({ baseURL: '/api', timeout: 10_000 })

export interface MachineRecord {
  id: string
  productionLineId: string
  workCenterId: string | null
  code: string
  name: string
  model: string | null
  serialNumber: string | null
  status: string
  isActive: boolean
  updatedAt: string
}

export interface MachineLineOption { id: string; code: string; name: string }
export interface WorkCenterOption { id: string; productionLineId: string; code: string; name: string }
export type MachineInput = Omit<MachineRecord, 'id' | 'updatedAt'>

export async function getMachineGridData() {
  const [machines, productionLines, workCenters] = await Promise.all([
    api.get<MachineRecord[]>('/machines/'),
    api.get<MachineLineOption[]>('/production-lines/'),
    api.get<WorkCenterOption[]>('/work-centers/'),
  ])
  return { machines: machines.data, productionLines: productionLines.data, workCenters: workCenters.data }
}

export async function createMachine(input: MachineInput) {
  return (await api.post<MachineRecord>('/machines/', input)).data
}

export async function updateMachine(id: string, input: MachineInput) {
  return (await api.put<MachineRecord>(`/machines/${id}`, input)).data
}
