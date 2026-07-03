export interface DashboardFilters {
  lines: LineOption[]
  shifts: ShiftOption[]
  defaultLineId: string | null
  defaultShiftCalendarId: string | null
}

export interface LineOption { id: string; code: string; name: string }
export interface ShiftOption {
  shiftCalendarId: string
  shiftId: string
  code: string
  name: string
  workDate: string
  startDateTime: string
  endDateTime: string
}

export type KpiHealthStatus = 'Unknown' | 'Good' | 'Warning' | 'Critical'

export interface OeeOverview {
  recordTime: string
  plannedTimeMinutes: number
  runTimeMinutes: number
  stopTimeMinutes: number
  targetQty: number
  totalQty: number
  goodQty: number
  scrapQty: number
  availability: number
  performance: number
  quality: number
  oee: number
  oeeStatus: KpiHealthStatus
  availabilityStatus: KpiHealthStatus
  performanceStatus: KpiHealthStatus
  qualityStatus: KpiHealthStatus
}

export interface LineStatus {
  snapshotTime: string
  status: string
  statusDurationMinutes: number
  cycleTimeTargetSeconds: number
  cycleTimeActualSeconds: number
  manPowerTarget: number
  manPowerActual: number
  issuesCount: number
  exceptionsCount: number
  maintenanceRequestCount: number
}

export interface LineKpi {
  snapshotTime: string
  productivity: number
  fttq: number
  lastShiftQty: number
  avgLotSizeWeek: number
  lastChangeoverMinutes: number
  avgChangeoverMinutesWeek: number
}

export interface HourlyProduction {
  periodStart: string
  periodEnd: string
  hourLabel: string
  targetQty: number
  actualQty: number
  goodQty: number
  scrapQty: number
}

export interface DowntimeEvent {
  id: string
  machineCode: string | null
  reasonCode: string | null
  reasonName: string | null
  startTime: string
  endTime: string | null
  startLabel: string
  endLabel: string | null
  durationMinutes: number
  downtimeType: 'Planned' | 'Unplanned' | string
  isPlanned: boolean
  comment: string | null
}

export interface LineOverview {
  lineId: string
  shiftCalendarId: string
  productionRunId: string
  lineCode: string
  lineName: string
  shiftName: string
  workDate: string
  materialNumber: string
  materialDescription: string
  productionVersion: string
  startTime: string
  endTime: string | null
  oee: OeeOverview
  lineStatus: LineStatus
  kpi: LineKpi
  hourlyProduction: HourlyProduction[]
  downtimeEvents: DowntimeEvent[]
}
