# Enterprise Hospital Management System
# 04 Software Architecture

## Architecture Style

The system uses a modular monolith with Clean Architecture, Domain Driven Design, MVVM for desktop presentation, REST API communication, and SOLID design principles.

This architecture is selected because Version 1 serves a single hospital and does not require the operational complexity of microservices. Strong internal module boundaries still allow future extraction or service decomposition if the product later requires SaaS scale.

## High-Level Runtime Shape

- WPF desktop client communicates with backend services through REST APIs.
- ASP.NET Core Web API hosts application workflows and module orchestration.
- PostgreSQL 17 stores system-of-record data.
- SQLite stores constrained local cache data for the desktop client.
- Redis provides distributed caching where deployment scale requires it.
- Hangfire executes background jobs such as notifications, exports, scheduled maintenance, and report preparation.
- Serilog records structured diagnostic logs.

## Architecture Layers

### Presentation Layer

- WPF views and view models.
- MVVM command and binding logic.
- Desktop navigation, dialogs, validation display, and user interaction flow.

Maintainability consideration: Presentation logic must remain separate from domain and application rules so workflows can be tested and evolved without UI rewrites.

### API Layer

- ASP.NET Core Web API surface.
- Authentication and authorization enforcement.
- Request validation boundary.
- Response formatting and error translation.

Maintainability consideration: API controllers should be thin orchestration boundaries, not business-rule containers.

### Application Layer

- Use cases and workflows.
- Module service contracts.
- Transaction orchestration.
- Validation coordination.
- Authorization intent checks.

Maintainability consideration: Application services should express business workflows in technology-neutral terms.

### Domain Layer

- Domain entities, value objects, aggregates, domain services, policies, and domain events.
- Business invariants and lifecycle rules.

Maintainability consideration: Domain code must remain independent of frameworks so it can survive infrastructure changes.

### Infrastructure Layer

- EF Core persistence.
- PostgreSQL integration.
- SQLite cache implementation.
- Redis cache implementation.
- Hangfire job execution.
- Serilog sinks.
- File generation through QuestPDF and ClosedXML.
- External service adapters where later approved.

Maintainability consideration: Infrastructure concerns should be replaceable behind interfaces owned by application or domain layers.

## Dependency Rules

- Domain depends on no other project layer.
- Application depends on Domain and shared abstractions.
- Presentation depends on application-facing contracts and desktop infrastructure.
- API depends on application services and infrastructure composition.
- Infrastructure depends inward on application and domain abstractions.
- Cross-module access must occur through approved application contracts or shared kernel concepts.

Technical justification: Dependency inversion keeps business logic testable and prevents framework lock-in from spreading through the system.

## Module Boundaries

Each business module owns its domain rules, application workflows, validation, authorization policies, and persistence mapping. Shared concepts should be promoted only when multiple modules require stable, generic meaning.

Modules:

- Authentication.
- User Management.
- Role Management.
- Patient Management.
- Doctor Management.
- Appointments.
- Queue Management.
- Consultation.
- Prescription.
- Laboratory.
- Pharmacy.
- Billing.
- Inventory.
- Reports.
- Notifications.
- Settings.
- Audit Logs.

Long-term maintainability requires avoiding direct data ownership leakage between modules. For example, Billing may reference patient and visit context, but it should not own patient demographics.

## Communication

- Desktop-to-backend communication uses REST over HTTPS.
- Backend module communication occurs in-process through application contracts.
- Domain events may be used inside the monolith for decoupling module reactions.
- Background jobs may process application-level commands or scheduled operations.
- No module should bypass another module's application boundary to mutate owned state.

## Error Handling Strategy

- Domain errors represent business rule violations.
- Validation errors represent invalid input or missing required data.
- Authorization errors represent denied actions.
- Infrastructure errors represent unavailable resources or technical failures.
- API responses should translate errors into standardized response structures.
- Desktop UI should show actionable user messages without leaking internal details.
- Diagnostic logs should preserve technical details for support.

Maintainability consideration: A consistent error taxonomy prevents each module from inventing incompatible failure behavior.

## Caching Strategy

- PostgreSQL remains the source of truth.
- Redis may cache reference data, permissions, configuration, and read-heavy data where freshness rules are clear.
- SQLite may cache desktop reference data, recent lookup data, and selected read-only operational data.
- Cached data must have explicit invalidation, expiration, or refresh policy.
- Clinical and financial write operations should not depend on stale cache state.

Technical justification: Caching improves responsiveness but can endanger correctness if ownership and freshness are unclear.

## Configuration Strategy

- Environment-specific configuration must be externalized.
- Secrets must be stored in secure secret stores or protected deployment configuration.
- Hospital settings are business configuration and must be managed through the Settings module.
- Technical configuration and business configuration must not be mixed.
- Configuration changes that affect behavior should be auditable where appropriate.

## Deployment Strategy

- Desktop client distributed through MSIX and Microsoft Store.
- Backend deployed to self-hosted hospital server or cloud-hosted environment.
- PostgreSQL, Redis, Hangfire storage, logs, and backups deployed according to environment profile.
- Deployment must support versioning, rollback, health checks, and migration governance.

Maintainability consideration: The same application architecture should support self-hosted and cloud-hosted models with configuration differences rather than code forks.

