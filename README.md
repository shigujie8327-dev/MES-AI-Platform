# MES AI Platform

MES AI Platform is an enterprise-oriented manufacturing platform that combines MES production data, shopfloor analytics, and a future AI Copilot. The current MVP delivers a complete Dashboard read model, realistic demonstration data, REST APIs, and a responsive React dashboard for monitoring line performance.

## Dashboard Preview

![MES AI Platform Dashboard](docs/images/dashboard-overview.png)

## Tech Stack

### Backend

- ASP.NET Core 10 and C#
- Entity Framework Core 10
- PostgreSQL with Npgsql
- Clean Architecture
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
- OEE, line status, KPI, hourly production, and downtime models
- Idempotent demo data for `07060189 CMA Welding Line`
- Aggregated Dashboard read API and filter API
- Functional production-line and shift filters
- Automatic Dashboard refresh every 30 seconds
- Loading, error, empty, and stale-data states
- Responsive industrial Dashboard layout
- OEE gauges, hourly production chart, and downtime timeline
- Frontend-friendly date, time, percentage, quantity, and duration formatting

## Architecture Overview

The solution follows Clean Architecture. Dependencies point inward so that the manufacturing domain remains independent from database and web concerns.

```text
MES.Api
  │  HTTP endpoints, Swagger, dependency injection
  ▼
MES.Application
  │  DTOs, service contracts, application services
  ▼
MES.Domain
     Entities, value concepts, enums, domain rules

MES.Infrastructure
     EF Core, PostgreSQL, repositories, seed data,
     Dashboard read-model implementation

frontend/mes-dashboard
     React Dashboard consuming MES.Api through /api
```

Key project directories:

```text
MES.Api/                 HTTP API and Dashboard controllers
MES.Application/         DTOs, interfaces, and application services
MES.Domain/              Manufacturing and AI domain entities
MES.Infrastructure/      EF Core, repositories, seed data, and read services
MES.Shared/              Shared contracts
frontend/mes-dashboard/  React Dashboard frontend
docs/                    Design notes, roadmap, and screenshots
```

## Run the Backend

Requirements:

- .NET 10 SDK
- PostgreSQL running on `localhost:5432`
- A valid database connection string in the API configuration

From the repository root:

```bash
dotnet restore MES-AI-Platform.sln
dotnet build MES-AI-Platform.sln
dotnet run --project MES.Api/MES.Api.csproj
```

The API runs at [http://localhost:5205](http://localhost:5205), with Swagger at [http://localhost:5205/swagger](http://localhost:5205/swagger).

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

Create a production build with:

```bash
cd frontend/mes-dashboard
npm run lint
npm run build
```

## Current Roadmap

- ✅ **Sprint 0:** Environment Setup
- ✅ **Sprint 1:** Foundation Backend
- ✅ **Sprint 2A:** Dashboard Core Data Model
- ✅ **Sprint 2A+:** Dashboard API + Seed Data
- ✅ **Sprint 3:** Dashboard Frontend MVP
- ✅ **Sprint 4:** Dashboard Polish & Interaction
- ✅ **Sprint 4.5:** Project Packaging
- ✅ **Sprint 5:** OEE / KPI Calculation Engine
- ✅ **Sprint 2B:** Quality / Alarm / Maintenance Data Model
- ➡️ **Sprint 6A:** Master Data Maintenance UI
- ➡️ **Sprint 6B:** Production / Quality / Alarm / Maintenance UI
- ⏳ **Sprint 7:** AI Copilot Basic Chat
- ⏳ **Sprint 8:** AI Dashboard Analysis
- ⏳ **Sprint 9:** Knowledge Base / RAG

See the [detailed development roadmap](docs/roadmap.md) for scope and delivery boundaries. Operational maintenance interfaces are completed before AI development begins.
