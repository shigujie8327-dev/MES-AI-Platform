# MES AI Platform Development Roadmap

This roadmap reflects the code currently delivered in the repository. Sprint status is updated when working code, documentation, and a runnable application state are available.

## Status Summary

| Sprint | Scope | Status |
| --- | --- | --- |
| Sprint 0 | Environment and solution setup | Completed |
| Sprint 1 | Clean Architecture and PostgreSQL foundation | Completed |
| Sprint 2A | MES core model and Dashboard MVP | Completed |
| Sprint 2B | Manufacturing workflows | Next |
| Sprint 3 | Authentication and authorization | Planned |
| Sprint 4 | Real-time equipment integration | Planned |
| Sprint 5 | AI Copilot | Planned |
| Sprint 6 | Knowledge Base (RAG) | Planned |
| Sprint 7 | Manufacturing analytics | Planned |
| Sprint 8 | Docker and deployment | Planned |

## Sprint 0 — Environment (Completed)

- Confirm .NET SDK and frontend toolchain
- Create the solution and initial project structure
- Verify restore and build workflows

## Sprint 1 — Architecture and Persistence (Completed)

- Establish API, Application, Domain, Infrastructure, and Shared layers
- Integrate Entity Framework Core and PostgreSQL
- Add the generic repository, dependency injection, and initial migrations

## Sprint 2A — MES Core and Dashboard MVP (Completed)

- Model the factory, plant, production line, work center, and machine hierarchy
- Model production orders, production runs, shifts, OEE, hourly production, and downtime
- Add idempotent demonstration data for the CMA welding line
- Expose Dashboard filter and line-overview REST APIs
- Deliver the responsive React Dashboard with filters and automatic refresh
- Add OEE, KPI, hourly production, and downtime visualizations
- Handle loading, error, empty, and stale-data states

## Sprint 2B — Manufacturing Workflows (Next)

- Complete material, equipment, and production master-data workflows
- Add production-order creation, assignment, release, execution, and completion flows
- Add device registration and operational status management
- Add quality inspection, defect handling, and traceability records
- Add application validation, business rules, CRUD APIs, and database migrations
- Add automated tests for domain rules and critical API workflows

## Sprint 3 — Authentication and Authorization (Planned)

- Add user authentication
- Define operator, supervisor, engineer, and administrator roles
- Enforce role-based API and Dashboard access
- Add audit trails for operational changes

## Sprint 4 — Real-Time Equipment Integration (Planned)

- Ingest machine states and production signals
- Add alarms, maintenance events, and live status updates
- Replace or supplement polling with real-time Dashboard updates

## Sprint 5 — AI Copilot (Planned)

- Add AI-assisted workflows for MES operations
- Support natural-language queries over production data
- Add governed prompt templates, chat sessions, and safety boundaries

## Sprint 6 — Knowledge Base and RAG (Planned)

- Ingest SOPs, manuals, and troubleshooting documents
- Add document chunking, embeddings, retrieval, and citations
- Connect contextual retrieval to the AI Copilot

## Sprint 7 — Manufacturing Analytics (Planned)

- Expand analysis of throughput, downtime, quality, and OEE
- Add trends, comparisons, root-cause views, and reporting endpoints
- Introduce anomaly detection and operational recommendations

## Sprint 8 — Docker and Deployment (Planned)

- Containerize the API, frontend, and PostgreSQL dependencies
- Add environment configuration and deployment scripts
- Add CI checks, production observability, backup, and recovery guidance

## Current Delivery Boundary

The repository currently delivers a runnable Dashboard MVP backed by realistic demonstration data. Sprint 2B manufacturing workflows, authentication, live equipment connectivity, and AI features are not part of the completed MVP.
