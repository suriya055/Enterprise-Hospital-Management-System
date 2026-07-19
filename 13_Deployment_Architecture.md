# Enterprise Hospital Management System
# 13 Deployment Architecture

## Deployment Models

The product supports two deployment models:

- Self-hosted hospital server.
- Cloud-hosted backend.

The WPF desktop client is distributed through MSIX and Microsoft Store.

## Self Hosted

### Overview

In self-hosted mode, the hospital or implementation partner operates the backend services and PostgreSQL database on hospital-controlled infrastructure.

### Components

- Windows desktop clients installed through MSIX.
- ASP.NET Core backend API.
- PostgreSQL 17 database.
- Optional Redis instance for distributed caching.
- Hangfire processing hosted with backend or approved worker process.
- Log storage and monitoring tools.
- Backup storage.

### Considerations

- Installation must include prerequisites, configuration validation, database setup, backup scheduling, and service health verification.
- Self-hosted environments require clear hardware, network, security, and support requirements.
- Updates must account for local IT capability and maintenance windows.

Technical justification: Some hospitals require local control of data and infrastructure.

Maintainability consideration: Self-hosted deployment must avoid manual undocumented steps.

## Cloud Hosted

### Overview

In cloud-hosted mode, backend services and data stores run in managed or centrally operated infrastructure while desktop clients connect securely over the network.

### Components

- Windows desktop clients installed through MSIX.
- Cloud-hosted ASP.NET Core backend API.
- Managed or hosted PostgreSQL.
- Managed Redis where required.
- Hosted background job processing.
- Centralized logs, metrics, alerts, and backup automation.

### Considerations

- Cloud deployments should provide stronger availability, observability, backup automation, and centralized support.
- Network latency and regional data residency requirements must be evaluated.
- Secrets, certificates, and infrastructure access must be managed through secure cloud practices.

Technical justification: Cloud hosting simplifies operations for customers without strong local IT teams.

Maintainability consideration: Cloud and self-hosted deployments should share application code and differ through configuration and infrastructure.

## Microsoft Store

- Desktop releases must follow Microsoft Store packaging, certification, privacy, and update policies.
- Store metadata, release notes, screenshots, and privacy statements must be maintained.
- Version compatibility with backend API versions must be planned.

Technical justification: Microsoft Store distribution simplifies installation and update delivery for Windows users.

Maintainability consideration: Store release governance must coordinate with backend compatibility windows.

## MSIX

- MSIX packaging must include signing, versioning, installation behavior, update behavior, and capability declarations.
- Desktop configuration should avoid embedding environment-specific secrets.
- Local data locations must follow Windows application data guidance.
- Upgrade and uninstall behavior must protect user configuration and approved cache data.

Technical justification: MSIX provides modern Windows deployment and update semantics.

Maintainability consideration: Packaging should be automated to reduce release errors.

## Versioning

- Desktop, backend, database, and API versions must be tracked.
- Semantic versioning or an approved release versioning scheme should be adopted.
- Backend API compatibility must support desktop clients that update at different times.
- Database migration version must be linked to application release version.

Technical justification: Distributed client update timing requires deliberate compatibility planning.

Maintainability consideration: Clear version relationships simplify support and rollback decisions.

## Rollback Strategy

- Backend rollback must consider database migration compatibility.
- Desktop rollback depends on MSIX and Microsoft Store capabilities and must be planned.
- Database rollback should avoid destructive migrations and require tested restore procedures for high-risk changes.
- Release notes must identify rollback constraints before deployment.

Technical justification: Failed releases can disrupt hospital operations.

Maintainability consideration: Rollback strategy must be tested before it is needed in production.

## Deployment Governance

- Every release should include deployment checklist, migration plan, smoke test plan, monitoring plan, and rollback plan.
- Production deployments should be logged and approved.
- Post-deployment validation must include authentication, patient search, appointment flow, billing lookup, background jobs, and logging.

