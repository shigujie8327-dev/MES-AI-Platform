# MES AI Platform

An enterprise-oriented AI Manufacturing Platform that combines MES production data, shopfloor analytics, and a future AI Copilot. The current release provides a complete Dashboard read model, realistic demo data, REST APIs, and a responsive React dashboard.

![MES Dashboard overview](docs/images/dashboard-overview.png)

## Tech Stack

### Backend

- ASP.NET Core 10 and C#
- Entity Framework Core 10
- PostgreSQL with Npgsql
- Clean Architecture projects: Domain, Application, Infrastructure, API, Shared
- Swagger / OpenAPI

### Frontend

- React 19, Vite, and TypeScript
- Tailwind CSS
- ECharts through `echarts-for-react`
- Axios
- Lucide icons

## Current Features

- Factory → Plant → Production Line → Work Center → Machine hierarchy
- Production orders, production runs, shifts, and shift calendars
- OEE, line status, KPI, hourly production, and downtime data models
- Idempotent demo data for line `07060189 CMA Welding Line`
- Aggregated Dashboard read API and filter API
- Functional line and shift filters
- Automatic Dashboard refresh every 30 seconds
- Loading, error, empty, and stale-data states
- Responsive industrial Dashboard layout
- OEE gauges, hourly production bar chart, and downtime timeline

## Run the Backend

Requirements: .NET 10 SDK and PostgreSQL on `localhost:5432`.

```bash
dotnet restore MES-AI-Platform.sln
dotnet build MES-AI-Platform.sln
dotnet run --project MES.Api/MES.Api.csproj
```

The API runs at [http://localhost:5205](http://localhost:5205). Swagger is available at [http://localhost:5205/swagger](http://localhost:5205/swagger).

Dashboard endpoints:

```text
GET /api/dashboard/filters
GET /api/dashboard/line-overview
GET /api/dashboard/line-overview?lineId={lineId}&shiftCalendarId={shiftCalendarId}
```

## Run the Frontend

Requirements: Node.js 22+ and npm.

```bash
cd frontend/mes-dashboard
npm install
npm run dev
```

Open [http://127.0.0.1:5173](http://127.0.0.1:5173). Vite proxies `/api` requests to `http://localhost:5205`.

Production build:

```bash
cd frontend/mes-dashboard
npm run lint
npm run build
```

## Project Structure

```text
MES.Api/                 HTTP API and Dashboard controller
MES.Application/         DTOs, interfaces, and application services
MES.Domain/              Manufacturing domain entities
MES.Infrastructure/      EF Core, repositories, seed data, and read services
MES.Shared/              Shared contracts
frontend/mes-dashboard/  React Dashboard frontend
docs/                    Roadmap, principles, and screenshots
```

Sprint 2B, authentication, and AI Copilot features are intentionally outside the current scope.
