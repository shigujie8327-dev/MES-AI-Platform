import type { KpiHealthStatus } from '../types/dashboard'

const statusColors: Record<KpiHealthStatus, string> = {
  Good: '#16a34a',
  Warning: '#f59e0b',
  Critical: '#dc2626',
  Unknown: '#94a3b8',
}

export function getKpiStatusColor(status: KpiHealthStatus): string {
  return statusColors[status] ?? statusColors.Unknown
}
