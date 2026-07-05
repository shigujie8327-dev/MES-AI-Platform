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
| Sprint 6A | Master Data Maintenance UI | ✅ Completed |
| Sprint 6B | Production / Quality / Alarm / Maintenance UI | ✅ Completed |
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

## Completed Operational UI

### Sprint 6A — Master Data Maintenance UI

- Added list, create, edit, copy, delete/disable, refresh, and export workflows
- Covered production lines, machines, materials, shifts, downtime reasons, defect reasons, and alarm definitions
- Added reusable management grid, filter strip, toolbar, modal, status badge, and lookup patterns
- Preserved Chinese and English UI support

### Sprint 6B — Production / Quality / Alarm / Maintenance UI

- Added production order, production run, hourly production, and downtime event management screens
- Added quality inspection and defect-record management screens
- Added alarm event management with acknowledgement and clearance fields
- Added maintenance request and maintenance work-order management screens
- Connected operational records to machines, production runs, materials, defect reasons, alarm definitions, and maintenance requests
- Added demo operational seed records for quality, alarm, and maintenance workflows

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

The backend foundation, Dashboard, OEE/KPI engine, health status integration, bilingual UI, Sprint 2B domain model, Sprint 6A master-data maintenance UI, and Sprint 6B operational maintenance UI are complete. AI development starts next with Sprint 7.
