import axios from 'axios'
import type { DashboardFilters, LineOverview } from '../types/dashboard'

const api = axios.create({ baseURL: '/api', timeout: 10_000 })

export async function getDashboardFilters(): Promise<DashboardFilters> {
  const response = await api.get<DashboardFilters>('/dashboard/filters')
  return response.data
}

export async function getLineOverview(
  lineId?: string,
  shiftCalendarId?: string,
): Promise<LineOverview> {
  const response = await api.get<LineOverview>('/dashboard/line-overview', {
    params: lineId && shiftCalendarId ? { lineId, shiftCalendarId } : undefined,
  })
  return response.data
}
