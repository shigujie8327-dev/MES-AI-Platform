# MES-AI-Copilot Development Roadmap

This project will follow the sprint plan below.

## Sprint 0 — Environment
- Confirm .NET SDK and toolchain
- Create solution and initial project structure
- Verify NuGet restore and build

## Sprint 1 — Base Architecture
- Define layered structure: API, Application, Domain, Infrastructure, Shared
- Add sample domain model and service flow
- Establish in-memory repository and API endpoints

## Sprint 2 — Device
- Model device master data
- Add device registration and CRUD APIs
- Connect to persistence layer

## Sprint 3 — WorkOrder
- Model work orders and statuses
- Support creation, assignment, and state transitions

## Sprint 4 — Production
- Track production execution and progress
- Link work orders to production events

## Sprint 5 — Quality
- Add quality inspection and defect handling
- Support quality records and failure analysis

## Sprint 6 — Dashboard
- Provide operational dashboards and KPI views
- Expose summary endpoints for supervisors and operators

## Sprint 7 — AI Copilot
- Add AI-assisted workflows for MES operations
- Support natural language interaction for common tasks

## Sprint 8 — Knowledge Base (RAG)
- Build knowledge retrieval over SOPs, manuals, and troubleshooting documents
- Connect AI Copilot to context-aware retrieval

## Sprint 9 — Manufacturing Analytics
- Add analytics on throughput, downtime, quality, and OEE
- Create reporting and insights endpoints

## Sprint 10 — Docker & Deployment
- Containerize the solution
- Prepare deployment scripts and environment configuration
