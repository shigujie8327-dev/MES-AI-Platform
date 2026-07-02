# MES-AI-Copilot

A layered .NET solution for building an AI-assisted MES platform.

This repository is being developed as a flagship portfolio project, not as a toy exercise.

## Project Principles

- Every sprint will have its own Git commit.
- Every sprint must remain runnable.
- Every sprint must update the README and documentation.
- The Git history should show the complete development journey.

## Current Status

Completed:
- Sprint 0: environment and SDK setup
- Sprint 1: base architecture with API, Application, Domain, Infrastructure, and Shared projects
- Initial API endpoint for work items

## Planned Sprint Roadmap

- Sprint 0 — Environment
- Sprint 1 — Base Architecture
- Sprint 2 — Device
- Sprint 3 — WorkOrder
- Sprint 4 — Production
- Sprint 5 — Quality
- Sprint 6 — Dashboard
- Sprint 7 — AI Copilot
- Sprint 8 — Knowledge Base (RAG)
- Sprint 9 — Manufacturing Analytics
- Sprint 10 — Docker & Deployment

## Development Notes

The solution currently includes:
- MES.Api
- MES.Application
- MES.Domain
- MES.Infrastructure
- MES.Shared

## Run

```bash
dotnet build MES-AI-Copilot.sln
dotnet run --project MES.Api/MES.Api.csproj --urls http://localhost:5000
```

See [docs/roadmap.md](docs/roadmap.md) for the full plan and [docs/development-principles.md](docs/development-principles.md) for the project rules.
