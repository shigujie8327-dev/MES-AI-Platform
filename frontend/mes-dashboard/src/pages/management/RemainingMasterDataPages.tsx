import { ConfiguredMasterDataPage, type MasterDataConfig } from './ConfiguredMasterDataPage'

const shifts: MasterDataConfig = {
  title: 'Shifts', subtitle: 'Plant shift definitions and working-time patterns', eyebrow: 'Master Data / Shift Configuration', endpoint: '/shifts', entityName: 'shifts', searchPlaceholder: 'Shift code, name...',
  filters: [{ key: 'plantId', label: 'Plant', lookupEndpoint: '/plants' }, { key: 'isNightShift', label: 'Night Shift', trueLabel: 'Night', falseLabel: 'Day Shift' }, { key: 'isActive', label: 'Active' }],
  columns: [{ key: 'code', label: 'Shift Code' }, { key: 'name', label: 'Shift Name', width: '180px' }, { key: 'plantId', label: 'Plant', lookupEndpoint: '/plants', width: '180px' }, { key: 'startTime', label: 'Start Time' }, { key: 'endTime', label: 'End Time' }, { key: 'isNightShift', label: 'Night Shift', badge: true }, { key: 'isActive', label: 'Active', badge: true }, { key: 'updatedAt', label: 'Modified At', width: '165px' }],
  fields: [{ key: 'code', label: 'Shift Code', required: true, maxLength: 50 }, { key: 'name', label: 'Shift Name', required: true, maxLength: 100 }, { key: 'plantId', label: 'Plant', required: true, lookupEndpoint: '/plants' }, { key: 'startTime', label: 'Start Time', type: 'time', required: true, defaultValue: '07:00' }, { key: 'endTime', label: 'End Time', type: 'time', required: true, defaultValue: '15:00' }, { key: 'isNightShift', label: 'Night Shift', type: 'checkbox', defaultValue: false }, { key: 'isActive', label: 'Active', type: 'checkbox', defaultValue: true }],
}
const downtime: MasterDataConfig = {
  title: 'Downtime Reasons', subtitle: 'Standard reasons used to classify planned and unplanned downtime', eyebrow: 'Master Data / Downtime Classification', endpoint: '/downtime-reasons', entityName: 'downtime reasons', searchPlaceholder: 'Reason code, name, category...',
  filters: [{ key: 'category', label: 'Category' }, { key: 'isPlanned', label: 'Planned', trueLabel: 'Planned', falseLabel: 'Unplanned' }, { key: 'isActive', label: 'Active' }],
  columns: [{ key: 'code', label: 'Reason Code' }, { key: 'name', label: 'Reason Name', width: '220px' }, { key: 'category', label: 'Category' }, { key: 'isPlanned', label: 'Planned', badge: true }, { key: 'isActive', label: 'Active', badge: true }, { key: 'updatedAt', label: 'Modified At', width: '165px' }],
  fields: [{ key: 'code', label: 'Reason Code', required: true, maxLength: 50 }, { key: 'name', label: 'Reason Name', required: true, maxLength: 200 }, { key: 'category', label: 'Category', type: 'select', required: true, defaultValue: 'Unplanned', options: ['Unplanned', 'Planned', 'Equipment', 'Material', 'Quality', 'Personnel', 'Other'] }, { key: 'isPlanned', label: 'Planned Downtime', type: 'checkbox', defaultValue: false }, { key: 'isActive', label: 'Active', type: 'checkbox', defaultValue: true }],
}
const defects: MasterDataConfig = {
  title: 'Defect Reasons', subtitle: 'Standard quality defect reason catalog', eyebrow: 'Master Data / Quality Classification', endpoint: '/defect-reasons', entityName: 'defect reasons', searchPlaceholder: 'Defect code, name, description...',
  filters: [{ key: 'category', label: 'Category' }, { key: 'isActive', label: 'Active' }],
  columns: [{ key: 'code', label: 'Defect Code' }, { key: 'name', label: 'Defect Name', width: '220px' }, { key: 'description', label: 'Description', width: '300px' }, { key: 'category', label: 'Category' }, { key: 'isActive', label: 'Active', badge: true }, { key: 'updatedAt', label: 'Modified At', width: '165px' }],
  fields: [{ key: 'code', label: 'Defect Code', required: true, maxLength: 50 }, { key: 'name', label: 'Defect Name', required: true, maxLength: 200 }, { key: 'category', label: 'Category', type: 'select', required: true, defaultValue: 'Process', options: ['Process', 'Material', 'Assembly', 'Appearance', 'Dimension', 'Functional', 'Other'] }, { key: 'description', label: 'Description', type: 'textarea', maxLength: 1000, wide: true }, { key: 'isActive', label: 'Active', type: 'checkbox', defaultValue: true }],
}
const alarms: MasterDataConfig = {
  title: 'Alarm Definitions', subtitle: 'Alarm catalog with levels, causes and recommended actions', eyebrow: 'Master Data / Alarm Configuration', endpoint: '/alarm-definitions', entityName: 'alarm definitions', searchPlaceholder: 'Alarm code, name, description...',
  filters: [{ key: 'alarmLevel', label: 'Alarm Level' }, { key: 'category', label: 'Category' }, { key: 'isActive', label: 'Active' }],
  columns: [{ key: 'code', label: 'Alarm Code' }, { key: 'name', label: 'Alarm Name', width: '220px' }, { key: 'alarmLevel', label: 'Level', badge: true }, { key: 'category', label: 'Category' }, { key: 'description', label: 'Description', width: '260px' }, { key: 'possibleCause', label: 'Possible Cause', width: '260px' }, { key: 'recommendedAction', label: 'Recommended Action', width: '280px' }, { key: 'isActive', label: 'Active', badge: true }, { key: 'updatedAt', label: 'Modified At', width: '165px' }],
  fields: [{ key: 'code', label: 'Alarm Code', required: true, maxLength: 100 }, { key: 'name', label: 'Alarm Name', required: true, maxLength: 200 }, { key: 'alarmLevel', label: 'Alarm Level', type: 'select', required: true, defaultValue: 'Warning', options: ['Info', 'Warning', 'Critical', 'Emergency'] }, { key: 'category', label: 'Category', required: true, maxLength: 50 }, { key: 'description', label: 'Description', type: 'textarea', maxLength: 1000, wide: true }, { key: 'possibleCause', label: 'Possible Cause', type: 'textarea', maxLength: 2000, wide: true }, { key: 'recommendedAction', label: 'Recommended Action', type: 'textarea', maxLength: 2000, wide: true }, { key: 'isActive', label: 'Active', type: 'checkbox', defaultValue: true }],
}

export const ShiftsPage = () => <ConfiguredMasterDataPage config={shifts} />
export const DowntimeReasonsPage = () => <ConfiguredMasterDataPage config={downtime} />
export const DefectReasonsPage = () => <ConfiguredMasterDataPage config={defects} />
export const AlarmDefinitionsPage = () => <ConfiguredMasterDataPage config={alarms} />
