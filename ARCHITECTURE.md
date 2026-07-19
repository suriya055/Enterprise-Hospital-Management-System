# Enterprise Hospital Management System — Architectural Overview

## Bounded Contexts & Subsystem Pipeline

```text
                                Enterprise Hospital Platform

                                         Identity
                                  Authentication / RBAC
                                           │
───────────────────────────────────────────────────────────────────────────────────────────

Master Data
Employee
Patient
Doctor

───────────────────────────────────────────────────────────────────────────────────────────

Appointment
        │
        ▼
Clinical Encounter (EMR)
        │
        ├──────────────┐
        ▼              ▼
Laboratory         Pharmacy
        │              │
        └──────┬───────┘
               ▼
      Billing & Insurance
               │
               ▼
Inventory & Procurement

───────────────────────────────────────────────────────────────────────────────────────────

Reporting & Analytics
(Read Models)

───────────────────────────────────────────────────────────────────────────────────────────

Notification &
External Integrations

───────────────────────────────────────────────────────────────────────────────────────────

Platform Operations

Docker | Redis | PostgreSQL | Hangfire | Prometheus | Grafana | Backup | PITR | Health Probes
```

---

## Technical Patterns & Standards
1. **Domain-Driven Design (DDD)**: Aggregate Roots (`Patient`, `DoctorProfile`, `Appointment`, `ClinicalEncounter`, `LabOrder`, `PharmacyOrder`, `BillingInvoice`, `InventoryItem`, `NotificationMessage`).
2. **CQRS & Read Models**: Materialized read-optimized analytics projections for executive reporting.
3. **Outbox Pattern**: Transactional outbox messages for reliable event dispatch across domain boundaries.
4. **StyleCop Governance**: Enforced zero compilation warnings/errors across all projects.
