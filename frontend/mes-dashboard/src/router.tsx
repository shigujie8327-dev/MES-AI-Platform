import { createBrowserRouter } from 'react-router-dom'
import App from './App'
import { DashboardLayout } from './layouts/DashboardLayout'
import { ManagementLayout } from './layouts/ManagementLayout'
import { ManagementHomePage } from './pages/management/ManagementHomePage'
import { MachinesPage } from './pages/management/MachinesPage'
import { MaterialsPage } from './pages/management/MaterialsPage'
import { ProductionLinesPage } from './pages/management/ProductionLinesPage'
import { AlarmDefinitionsPage, DefectReasonsPage, DowntimeReasonsPage, ShiftsPage } from './pages/management/RemainingMasterDataPages'
import { DowntimeEventsPage, HourlyProductionPage, ProductionOrdersPage, ProductionRunsPage } from './pages/management/ExecutionPages'
import { AlarmEventsPage, DefectRecordsPage, MaintenanceRequestsPage, MaintenanceWorkOrdersPage, QualityInspectionsPage } from './pages/management/EventPages'

export const router = createBrowserRouter([
  { element: <DashboardLayout />, children: [{ path: '/', element: <App /> }] },
  {
    path: '/management', element: <ManagementLayout />, children: [
      { index: true, element: <ManagementHomePage /> },
      { path: 'production-lines', element: <ProductionLinesPage /> },
      { path: 'machines', element: <MachinesPage /> },
      { path: 'materials', element: <MaterialsPage /> },
      { path: 'shifts', element: <ShiftsPage /> },
      { path: 'downtime-reasons', element: <DowntimeReasonsPage /> },
      { path: 'defect-reasons', element: <DefectReasonsPage /> },
      { path: 'alarm-definitions', element: <AlarmDefinitionsPage /> },
      { path: 'production-orders', element: <ProductionOrdersPage /> },
      { path: 'production-runs', element: <ProductionRunsPage /> },
      { path: 'hourly-production', element: <HourlyProductionPage /> },
      { path: 'downtime-events', element: <DowntimeEventsPage /> },
      { path: 'quality-inspections', element: <QualityInspectionsPage /> },
      { path: 'defect-records', element: <DefectRecordsPage /> },
      { path: 'alarm-events', element: <AlarmEventsPage /> },
      { path: 'maintenance-requests', element: <MaintenanceRequestsPage /> },
      { path: 'maintenance-work-orders', element: <MaintenanceWorkOrdersPage /> },
    ],
  },
])
