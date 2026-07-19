# Changelog — Enterprise Hospital Management System

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [0.17.0-release] - 2026-07-19

### Added
- **Phase 17 — Operations Subsystem**: Production `docker-compose.yml`, Dockerfile, Health Check Probes (`/health/live`, `/health/ready`), Prometheus & Grafana dashboard integration (`monitoring/`), automated PowerShell DB backup & PITR scripts (`scripts/`), and Disaster Recovery Runbooks (`docs/`).
- **Phase 16 — Notifications & Integrations Subsystem**: Multi-channel messaging engine (Email, SMS, WhatsApp, Push, Webhook), retry policy with exponential backoff, Dead-Letter Queue (DLQ) desk, versioned notification templates, and HL7 v2/FHIR R4 clinical adapters.
- **Phase 15 — Reporting & Analytics Subsystem**: CQRS read-optimized analytics projections (`ClinicalKpiSummary`, `OperationalKpiSummary`, `FinancialKpiSummary`, `SupplyChainKpiSummary`), multi-period analytics query engine, and WPF Executive Dashboard.
- **Phase 14 — Inventory & Procurement Subsystem**: Catalog items, stock batches, batch expiry tracking, supplier purchase orders, and goods receipts (`GRN-*`).
- **Phases 01–13**: Authentication, RBAC, Master Data, Employee, Patient, Doctor, Appointment, EMR, Laboratory, Pharmacy, and Billing Subsystems.
- **Developer Onboarding Suite**: `.env.example`, `appsettings.Development.example.json`, `.vscode/`, GitHub Actions CI workflow (`ci.yml`), `INSTALL.md`, `SETUP.md`, `RUNBOOK.md`, `TROUBLESHOOTING.md`, `DATABASE.md`, `DOCKER.md`, `ARCHITECTURE.md`, `ENVIRONMENT.md`.
