# Enterprise Hospital Management System
# 09 Database Architecture

## Scope

This document is high-level only. It intentionally excludes SQL, table definitions, entity framework mappings, database migrations, and physical schema details.

## Database Philosophy

PostgreSQL 17 is the source of truth for operational, clinical, administrative, inventory, and financial data. The database must protect integrity, support auditability, and provide reliable recovery.

SQLite and Redis are supporting stores only. They must not become independent sources of truth for core hospital records.

Technical justification: A single authoritative data store simplifies consistency for Version 1 and reduces operational risk.

Maintainability consideration: Supporting stores must have explicit ownership and rebuild strategies.

## Data Organization

Data should be organized by business module ownership and domain boundaries:

- Identity and access data.
- Patient identity and demographics.
- Provider and department data.
- Appointment and queue data.
- Clinical visit and consultation data.
- Prescription and pharmacy data.
- Laboratory order and result data.
- Billing and payment data.
- Inventory and stock movement data.
- Reporting read models or projections where approved.
- Settings and reference data.
- Audit and operational trace data.

Module ownership must be clear even when physical storage lives in one PostgreSQL database.

## Entity Categories

- Master data: Relatively stable records such as departments, service definitions, item catalog, and roles.
- Transactional data: Appointments, visits, bills, payments, prescriptions, lab orders, stock movements.
- Clinical data: Consultation records, prescription details, lab results, clinical observations.
- Financial data: Charges, payments, adjustments, refunds, and receipt references.
- Inventory data: Items, batches, stock positions, movements, expiry-related information.
- Security data: Users, roles, permissions, sessions, and security policy state.
- Configuration data: Hospital profile, numbering rules, operational settings.
- Audit data: Immutable action history and sensitive access records.

## Relationship Strategy

- Relationships should reflect aggregate boundaries and module ownership.
- Cross-module references should use stable identifiers and approved contracts.
- Deletion should be restricted for records with clinical, audit, financial, or operational history.
- Soft deactivation is preferred for master data that may be historically referenced.
- Referential integrity should protect critical business relationships.

Technical justification: Hospital records must preserve history and traceability.

Maintainability consideration: Relationship design should avoid tight coupling that makes future module changes expensive.

## Indexing Philosophy

- Indexes should support validated query patterns rather than speculative optimization.
- High-frequency searches such as patient lookup, appointment lookup, active queue, bills, prescriptions, lab orders, stock availability, and audit review should be planned early.
- Indexing strategy should consider write cost, storage cost, and maintenance overhead.
- Reporting workloads should not degrade core transactional performance.

Technical justification: Poor indexing affects reception, consultation, pharmacy, and billing throughput.

Maintainability consideration: Index decisions should be revisited using production telemetry and query analysis.

## Migration Strategy

- Migrations must be versioned, reviewed, and tested before release.
- Schema changes must be backward-compatible where deployment flow requires it.
- Data migrations must include validation, rollback consideration, and operational timing.
- Production migrations should be observable and included in release planning.

Technical justification: Database changes are among the highest-risk release activities.

Maintainability consideration: Migration discipline prevents drift between self-hosted and cloud deployments.

## Backup Strategy

- PostgreSQL backups must include scheduled full backups and recovery planning appropriate to deployment tier.
- Backup files must be protected from unauthorized access.
- Restore tests must be performed regularly.
- SQLite cache should be considered rebuildable and excluded from authoritative backup requirements unless later approved.
- Redis cache should be considered rebuildable unless a later design explicitly stores durable job or state data in it.

Technical justification: Restore capability matters more than backup creation alone.

Maintainability consideration: Backup procedures must be simple enough for self-hosted support teams to execute reliably.

