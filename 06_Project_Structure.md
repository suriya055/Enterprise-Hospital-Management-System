# Enterprise Hospital Management System
# 06 Project Structure

## Purpose

This document defines the intended repository organization for future implementation. It is not a request to create these folders during Phase 01.

## Root Structure

```text
/docs
/src
/tests
/database
/deployment
/build
/tools
```

## Desktop Structure

```text
/src/Desktop
  /Hospital.Desktop.App
  /Hospital.Desktop.Shell
  /Hospital.Desktop.Modules
  /Hospital.Desktop.Shared
  /Hospital.Desktop.Infrastructure
  /Hospital.Desktop.Tests
```

- App: WPF composition root, startup, application resources.
- Shell: Main window, navigation shell, layout regions, status bar.
- Modules: Module-specific views, view models, commands, and desktop workflows.
- Shared: Reusable desktop abstractions, UI primitives, validation display helpers.
- Infrastructure: API client, SQLite cache, local settings, MSIX support services.
- Tests: View model, command, and desktop interaction tests.

## Backend Structure

```text
/src/Backend
  /Hospital.Api
  /Hospital.Application
  /Hospital.Domain
  /Hospital.Infrastructure
  /Hospital.Modules
  /Hospital.Jobs
  /Hospital.Api.Tests
```

- Api: REST boundary, authentication boundary, response standards, OpenAPI configuration.
- Application: Use cases, module contracts, orchestration, validation coordination.
- Domain: Entities, value objects, aggregates, policies, domain events.
- Infrastructure: EF Core, PostgreSQL, Redis, Hangfire, Serilog, document generation adapters.
- Modules: Business module organization aligned to bounded contexts.
- Jobs: Background job definitions and scheduling coordination.
- Tests: API and application behavior tests.

## Shared Structure

```text
/src/Shared
  /Hospital.SharedKernel
  /Hospital.Contracts
  /Hospital.Observability
```

- SharedKernel: Minimal, stable concepts used across modules.
- Contracts: Approved cross-boundary contracts that do not expose persistence models.
- Observability: Shared logging, correlation, and diagnostic abstractions.

## Database Structure

```text
/database
  /architecture
  /migrations
  /seed-policy
  /backup
  /maintenance
```

- Architecture: Database design documentation.
- Migrations: Future migration artifacts governed by implementation phases.
- Seed Policy: Approved strategy for reference data.
- Backup: Backup and restore procedures.
- Maintenance: Index, vacuum, retention, and health-check policy documentation.

## Documentation Structure

```text
/docs
  /architecture
  /requirements
  /adr
  /security
  /deployment
  /operations
  /ui-ux
  /testing
```

- Architecture: System and module architecture.
- Requirements: Functional and non-functional requirements.
- ADR: Architecture Decision Records.
- Security: Threat model, RBAC matrix, audit policy, secrets policy.
- Deployment: Self-hosted, cloud, MSIX, Store release documentation.
- Operations: Backup, recovery, monitoring, support playbooks.
- UI-UX: Desktop design standards and workflow guidance.
- Testing: Test strategy, test plans, quality gates.

## Testing Structure

```text
/tests
  /Unit
  /Integration
  /Api
  /Desktop
  /Performance
  /Acceptance
  /TestData
```

- Unit: Domain and application rules.
- Integration: Infrastructure and persistence behavior.
- Api: REST contract and security behavior.
- Desktop: View models, navigation, validation, and UI workflow behavior.
- Performance: Load and responsiveness scenarios.
- Acceptance: Business workflow validation.
- TestData: Controlled non-production data sets.

## Deployment Structure

```text
/deployment
  /self-hosted
  /cloud
  /msix
  /store
  /monitoring
  /rollback
```

- Self-hosted: Hospital server installation and configuration guidance.
- Cloud: Cloud-hosted reference deployment.
- MSIX: Desktop packaging and signing process.
- Store: Microsoft Store submission and release process.
- Monitoring: Logs, health checks, alerts, and dashboards.
- Rollback: Version rollback and recovery procedures.

## Structure Governance

- Folder names should communicate ownership and layer responsibility.
- Module organization must not bypass Clean Architecture dependency rules.
- Generated files, binaries, local secrets, and environment-specific artifacts must remain outside source control.
- Documentation must be updated when architectural decisions alter structure.

