# MES AI Platform Development Roadmap

This is the canonical delivery roadmap for MES AI Platform. The current priority is to turn the completed backend and Dashboard foundation into maintainable MES workflows before beginning AI features.

## Overall Roadmap

| Sprint | Scope | Status |
| --- | --- | --- |
| Sprint 0 | Environment Setup | ✅ Completed |
| Sprint 1 | Backend Foundation | ✅ Completed |
| Sprint 2A | Dashboard Core Data Model | ✅ Completed |
| Sprint 2A+ | Dashboard API + Seed Data | ✅ Completed |
| Sprint 2B | Quality / Alarm / Maintenance Data Model | ✅ Completed |
| Sprint 3 | Dashboard Frontend MVP | ✅ Completed |
| Sprint 4 | Dashboard Polish | ✅ Completed |
| Sprint 4.5 | Project Packaging | ✅ Completed |
| Sprint 5 | OEE / KPI Calculation Engine | ✅ Completed |
| Sprint 6A | Master Data Maintenance UI | ➡️ Next |
| Sprint 6B | Production / Quality / Alarm / Maintenance UI | ➡️ Next sequence |
| Sprint 7 | AI Copilot Basic Chat | ⏳ Planned |
| Sprint 8 | AI Dashboard Analysis | ⏳ Planned |
| Sprint 9 | Knowledge Base / RAG | ⏳ Planned |

## Completed Foundation

### Sprint 0 — Environment Setup

- Established the .NET and frontend toolchains
- Created the solution and project structure
- Verified restore and build workflows

### Sprint 1 — Backend Foundation

- Established API, Application, Domain, Infrastructure, and Shared layers
- Integrated Entity Framework Core and PostgreSQL
- Added repositories, dependency injection, and migrations

### Sprint 2A / 2A+ — Dashboard Data and API

- Added organization, production, OEE, downtime, and Dashboard models
- Added realistic and repeatable Dashboard seed data
- Delivered Dashboard filters and line-overview APIs

### Sprint 2B — Quality / Alarm / Maintenance Data Model

- Added quality inspections, defects, and defect reasons
- Added alarm definitions and alarm events
- Added maintenance requests and maintenance work orders
- Added EF Core mappings, indexes, relationships, and PostgreSQL migration

### Sprint 3 / 4 — Dashboard Frontend

- Delivered the responsive React and TypeScript Dashboard
- Added filters, automatic refresh, states, visual polish, and bilingual UI
- Added status-based OEE gauge colors

### Sprint 4.5 — Project Packaging

- Aligned repository structure, README, roadmap, screenshots, and run instructions

### Sprint 5 — OEE / KPI Calculation Engine

- Added deterministic OEE and KPI calculation services
- Added Dashboard recalculation orchestration and API
- Added health classification for OEE, Availability, Performance, and Quality
- Added real shopfloor test data and automated calculation tests

## Next Delivery

### Sprint 6A — Master Data Maintenance UI

- Add list, create, edit, activate, and deactivate workflows
- Cover factories, plants, production lines, work centers, and machines
- Cover materials, shifts, and other required master data
- Add validation, loading, error, empty, and confirmation states
- Preserve Chinese and English UI support

### Sprint 6B — Production / Quality / Alarm / Maintenance UI

- Add production order and production-run operational screens
- Add quality inspection, defect recording, and defect-reason screens
- Add alarm event monitoring, acknowledgement, and clearance workflows
- Add maintenance request and work-order workflows
- Connect operational records to machines and production runs

## Planned AI Delivery

### Sprint 7 — AI Copilot Basic Chat

- Add model integration, chat sessions, messages, and prompt templates
- Deliver a governed Copilot API and basic chat interface

### Sprint 8 — AI Dashboard Analysis

- Give the Copilot structured access to Dashboard and KPI data
- Explain OEE losses, production gaps, alarms, quality issues, and downtime

### Sprint 9 — Knowledge Base / RAG

- Ingest SOPs, equipment manuals, and troubleshooting documents
- Add chunking, embeddings, retrieval, source metadata, and citations
- Connect contextual retrieval to the AI Copilot

## Current Delivery Boundary

The backend foundation, Dashboard, OEE/KPI engine, health status integration, bilingual UI, and Sprint 2B domain model are complete. Sprint 6A is the next implementation phase. AI development starts only after the operational maintenance interfaces in Sprint 6A and Sprint 6B.
