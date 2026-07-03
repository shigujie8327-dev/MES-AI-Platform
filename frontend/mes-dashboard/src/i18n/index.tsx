import { createContext, useContext, useMemo, useState, type ReactNode } from 'react'

export type Language = 'en' | 'zh'

const messages = {
  en: {
    demoFactory: 'Demo Factory', shanghaiPlant: 'Shanghai Plant', systemHealthy: 'System healthy', dataLive: 'Data live',
    updated: 'Updated', connecting: 'Connecting…', shopfloor: 'Shopfloor', liveOverview: 'Live overview', range: 'Range',
    thisShift: 'This Shift', from: 'From', to: 'To', line: 'Line', shift: 'Shift', apply: 'Apply',
    productionControlCenter: 'Production control center', productionRun: 'Production run', refreshFailed: 'Refresh failed',
    showingSnapshot: 'Showing the last successful snapshot.', materialNumber: 'Material Number', productionVersion: 'Production Version',
    startTime: 'Start Time', production: 'Production', run: 'Run', good: 'good', scrap: 'scrap', oeePerformance: 'OEE Performance',
    live: 'Live', overallOee: 'Overall OEE', availability: 'Availability', performance: 'Performance', quality: 'Quality',
    planned: 'Planned', stop: 'Stop', lineStatus: 'Line Status', currentStateDuration: 'Current state duration', cycleTime: 'Cycle Time',
    target: 'Target', manPower: 'Man Power', issues: 'Issues', exceptions: 'exceptions', maintenance: 'Maintenance',
    openRequests: 'Open requests', lineKpi: 'Line KPI', productivity: 'Productivity', current: 'current', firstTimeQuality: 'first time quality',
    lastShiftQty: 'Last Shift Qty', pieces: 'pieces', avgLotSize: 'Avg Lot Size', thisWeek: 'this week',
    lastChangeover: 'Last Changeover', latest: 'latest', avgChangeover: 'Avg Changeover', hourlyProduction: 'Hourly Production',
    pcsPerHour: 'PCS / HOUR', actual: 'Actual', downtimeTimeline: 'Downtime Timeline', unplanned: 'Unplanned',
    noDowntime: 'No downtime recorded', overview: 'Overview', analytics: 'Analytics', events: 'Events', settings: 'Settings',
    dashboardUnavailable: 'Dashboard unavailable', tryAgain: 'Try again', noDashboardData: 'No dashboard data',
    noProductionRun: 'No production run exists for the selected line and shift.', loadingDashboard: 'Loading dashboard',
    unableLoad: 'Unable to load dashboard data.', unableRefresh: 'Unable to refresh dashboard data.', english: 'EN', chinese: '中文',
    running: 'Running', unknown: 'Unknown', stopped: 'Stopped', equipmentFault: 'Equipment Fault', plannedChangeover: 'Planned Changeover',
  },
  zh: {
    demoFactory: '演示工厂', shanghaiPlant: '上海工厂', systemHealthy: '系统健康', dataLive: '数据实时',
    updated: '更新于', connecting: '连接中…', shopfloor: '生产现场', liveOverview: '实时概览', range: '范围',
    thisShift: '当前班次', from: '开始', to: '结束', line: '产线', shift: '班次', apply: '应用',
    productionControlCenter: '生产控制中心', productionRun: '生产运行', refreshFailed: '刷新失败',
    showingSnapshot: '正在显示最近一次成功的数据快照。', materialNumber: '物料编号', productionVersion: '生产版本',
    startTime: '开始时间', production: '产量', run: '运行', good: '良品', scrap: '废品', oeePerformance: 'OEE 绩效',
    live: '实时', overallOee: '综合 OEE', availability: '开动率', performance: '性能率', quality: '质量率',
    planned: '计划', stop: '停机', lineStatus: '产线状态', currentStateDuration: '当前状态持续时间', cycleTime: '周期时间',
    target: '目标', manPower: '人员', issues: '问题', exceptions: '异常', maintenance: '维护',
    openRequests: '未结请求', lineKpi: '产线 KPI', productivity: '生产效率', current: '当前', firstTimeQuality: '一次合格率',
    lastShiftQty: '上一班产量', pieces: '件', avgLotSize: '平均批量', thisWeek: '本周',
    lastChangeover: '最近换型', latest: '最近', avgChangeover: '平均换型', hourlyProduction: '小时产量',
    pcsPerHour: '件 / 小时', actual: '实际', downtimeTimeline: '停机时间线', unplanned: '非计划',
    noDowntime: '无停机记录', overview: '概览', analytics: '分析', events: '事件', settings: '设置',
    dashboardUnavailable: 'Dashboard 暂不可用', tryAgain: '重试', noDashboardData: '暂无 Dashboard 数据',
    noProductionRun: '所选产线和班次没有生产运行记录。', loadingDashboard: '正在加载 Dashboard',
    unableLoad: '无法加载 Dashboard 数据。', unableRefresh: '无法刷新 Dashboard 数据。', english: 'EN', chinese: '中文',
    running: '运行中', unknown: '未知', stopped: '已停机', equipmentFault: '设备故障', plannedChangeover: '计划换型',
  },
} as const

export type TranslationKey = keyof typeof messages.en

interface I18nContextValue {
  language: Language
  setLanguage: (language: Language) => void
  t: (key: TranslationKey) => string
  translateValue: (value: string | null) => string
}

const I18nContext = createContext<I18nContextValue | null>(null)

export function I18nProvider({ children }: { children: ReactNode }) {
  const [language, setLanguageState] = useState<Language>(() => localStorage.getItem('mes-language') === 'zh' ? 'zh' : 'en')
  const setLanguage = (next: Language) => { localStorage.setItem('mes-language', next); setLanguageState(next) }
  const value = useMemo<I18nContextValue>(() => ({
    language,
    setLanguage,
    t: (key) => messages[language][key],
    translateValue: (raw) => {
      if (!raw) return ''
      const keyByValue: Record<string, TranslationKey> = {
        Running: 'running', Unknown: 'unknown', Stopped: 'stopped', Planned: 'planned', Unplanned: 'unplanned',
        'Equipment Fault': 'equipmentFault', 'Planned Changeover': 'plannedChangeover', 'This Shift': 'thisShift',
      }
      return keyByValue[raw] ? messages[language][keyByValue[raw]] : raw
    },
  }), [language])
  return <I18nContext.Provider value={value}>{children}</I18nContext.Provider>
}

// oxlint-disable-next-line react/only-export-components -- provider and hook form one public i18n module.
export function useI18n() {
  const context = useContext(I18nContext)
  if (!context) throw new Error('useI18n must be used within I18nProvider')
  return context
}
