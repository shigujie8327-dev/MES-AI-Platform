import { createBrowserRouter } from 'react-router-dom'
import App from './App'
import { DashboardLayout } from './layouts/DashboardLayout'
import { ManagementLayout } from './layouts/ManagementLayout'
import { ManagementHomePage } from './pages/management/ManagementHomePage'
import { MachinesPage } from './pages/management/MachinesPage'
import { MaterialsPage } from './pages/management/MaterialsPage'
import { ProductionLinesPage } from './pages/management/ProductionLinesPage'
import { AlarmDefinitionsPage, DefectReasonsPage, DowntimeReasonsPage, ShiftsPage } from './pages/management/RemainingMasterDataPages'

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
    ],
  },
])
