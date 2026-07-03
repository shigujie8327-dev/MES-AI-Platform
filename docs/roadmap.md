# MES AI Platform Development Roadmap

This is the canonical delivery roadmap for MES AI Platform. It follows the intended execution order; sprint identifiers preserve the project's historical scope labels and are therefore not strictly numeric.

## Status Legend

- ✅ Completed
- ➡️ Next
- ⏳ Planned or in progress

## Overall Roadmap

| Delivery order | Sprint | Scope | Status |
| ---: | --- | --- | --- |
| 1 | Sprint 0 | Environment Setup | ✅ Completed |
| 2 | Sprint 1 | Foundation Backend | ✅ Completed |
| 3 | Sprint 2A | Dashboard Core Data Model | ✅ Completed |
| 4 | Sprint 2A+ | Dashboard API + Seed Data | ✅ Completed |
| 5 | Sprint 3 | Dashboard Frontend MVP | ✅ Completed |
| 6 | Sprint 4 | Dashboard Polish & Interaction | ✅ Completed |
| 7 | Sprint 4.5 | Project Packaging | ✅ Completed |
| 8 | Sprint 5 | OEE / KPI Calculation Engine | ➡️ Next |
| 9 | Sprint 2B | Quality / Alarm / Maintenance | ⏳ Planned |
| 10 | Sprint 6 | AI Copilot Basic Chat | ⏳ Planned |
| 11 | Sprint 7 | AI Dashboard Analysis | ⏳ Planned |
| 12 | Sprint 8 | Knowledge Base / RAG | ⏳ Planned |
| 13 | Sprint 9 | Manufacturing Analytics | ⏳ Planned |
| 14 | Sprint 10 | Authentication / Authorization | ⏳ Planned |
| 15 | Sprint 11 | Docker / Deployment | ⏳ Planned |
| 16 | Sprint 12 | Open Source Finalization | ⏳ Planned |

## Completed Foundation

### Sprint 0 — Environment Setup

- Confirm the .NET SDK and frontend toolchain
- Create the solution and initial project structure
- Verify restore and build workflows

### Sprint 1 — Foundation Backend

- Establish API, Application, Domain, Infrastructure, and Shared layers
- Integrate Entity Framework Core and PostgreSQL
- Add repositories, dependency injection, and database migrations

### Sprint 2A — Dashboard Core Data Model

- Model factories, plants, production lines, work centers, and machines
- Model production orders, production runs, shifts, OEE, hourly production, and downtime
- Create the Dashboard read-model contracts

### Sprint 2A+ — Dashboard API + Seed Data

- Add idempotent demonstration data for the CMA welding line
- Expose Dashboard filters and line-overview REST APIs
- Connect the Dashboard read model to PostgreSQL

### Sprint 3 — Dashboard Frontend MVP

- Build the responsive React and TypeScript Dashboard
- Add production-line and shift filters
- Add OEE, KPI, hourly production, and downtime visualizations

### Sprint 4 — Dashboard Polish & Interaction

- Add automatic refresh and stale-data handling
- Add loading, error, and empty states
- Improve responsive layout, navigation, formatting, and visual consistency

## Packaging

### Sprint 4.5 — Project Packaging (Completed)

- Keep the README, roadmap, screenshots, and repository structure aligned
- Verify clean setup and run instructions from a fresh checkout
- Add a project status summary and architecture documentation
- Prepare a clear handoff into the calculation-engine phase

## Next Delivery

### Sprint 5 — OEE / KPI Calculation Engine (Next)

- Formalize Availability, Performance, Quality, and OEE calculations
- Calculate KPIs by production line, shift, production order, and time range
- Define handling for missing, late, invalid, and partial production data
- Persist or derive calculation results through stable application contracts
- Add unit tests for formulas, edge cases, and aggregation boundaries
- Replace demonstration-only KPI assumptions with calculated results

## Planned Manufacturing Capabilities

### Sprint 2B — Quality / Alarm / Maintenance

- Add quality inspections, defects, scrap, and traceability records
- Add equipment alarms, acknowledgement, resolution, and downtime linkage
- Add maintenance plans, work orders, and equipment service history
- Connect quality and downtime outcomes to OEE calculations

## Planned AI Capabilities

### Sprint 6 — AI Copilot Basic Chat

- Add chat sessions, messages, prompt templates, and model integration
- Deliver a basic Copilot API and chat interface
- Add error handling, usage boundaries, and audit-ready metadata

### Sprint 7 — AI Dashboard Analysis

- Give the Copilot governed access to Dashboard and KPI data
- Explain OEE losses, production gaps, and downtime patterns
- Use structured tool calls so calculations remain deterministic

### Sprint 8 — Knowledge Base / RAG

- Ingest SOPs, equipment manuals, and troubleshooting documents
- Add chunking, embeddings, retrieval, source metadata, and citations
- Connect contextual retrieval to the AI Copilot

## Planned Platform Completion

### Sprint 9 — Manufacturing Analytics

- Expand throughput, downtime, quality, and OEE trend analysis
- Add comparisons, root-cause views, anomaly detection, and reporting

### Sprint 10 — Authentication / Authorization

- Add user authentication and role-based authorization
- Define operator, supervisor, engineer, and administrator access
- Add audit trails for operational and AI-assisted actions

### Sprint 11 — Docker / Deployment

- Containerize the API, frontend, and platform dependencies
- Add CI checks, environment configuration, observability, and backup guidance

### Sprint 12 — Open Source Finalization

- Add contribution, governance, security, and licensing documentation
- Finalize examples, screenshots, issue templates, and release notes
- Verify reproducible setup and publish the first stable release

## Current Delivery Boundary

The repository delivers the completed Dashboard experience and project packaging through Sprint 4.5. Sprint 5 is the active implementation phase; later manufacturing, AI, security, deployment, and open-source work remains planned.
