# Enterprise Hospital Management System
# 15 Architecture Decision Records

## ADR 001: Use Modular Monolith

- Decision: Build Version 1 as a modular monolith.
- Reason: Single-hospital scope does not justify microservice operational complexity.
- Alternatives: Microservices, traditional layered monolith.
- Trade-offs: A modular monolith requires strong governance to preserve boundaries, but it simplifies deployment, testing, transactions, and support.
- Maintainability: Internal boundaries allow future extraction if scale or team structure demands it.

## ADR 002: Use Clean Architecture

- Decision: Organize code around Clean Architecture dependency rules.
- Reason: Business rules must remain independent of UI, database, web framework, and infrastructure details.
- Alternatives: Transaction script architecture, active record, UI-driven architecture.
- Trade-offs: Clean Architecture adds structure and discipline, but reduces long-term coupling.
- Maintainability: Core domain and application logic can evolve without framework-driven rewrites.

## ADR 003: Use Domain Driven Design

- Decision: Apply DDD tactical and strategic thinking to module boundaries and business rules.
- Reason: Hospital workflows are domain-rich and require clear ownership of concepts.
- Alternatives: Database-first CRUD design.
- Trade-offs: DDD requires more upfront modeling, but prevents shallow models that become hard to change.
- Maintainability: Ubiquitous language improves communication between business and engineering teams.

## ADR 004: Use WPF on .NET 9 for Desktop

- Decision: Use WPF on .NET 9 for the Windows desktop client.
- Reason: The product is Windows desktop software and WPF provides mature desktop UI capability.
- Alternatives: WinUI, MAUI, web application, Electron.
- Trade-offs: WPF is Windows-specific, but aligns with the locked platform and desktop operational needs.
- Maintainability: MVVM and stable desktop patterns support testable UI logic.

## ADR 005: Use MVVM for Desktop

- Decision: Use MVVM for WPF presentation.
- Reason: MVVM separates views, state, commands, and presentation logic.
- Alternatives: Code-behind-heavy UI, MVP.
- Trade-offs: MVVM introduces view model structure, but improves testability and maintainability.
- Maintainability: View models can be tested without full UI automation.

## ADR 006: Use ASP.NET Core 9 Web API

- Decision: Use ASP.NET Core 9 Web API for backend services.
- Reason: It is the locked backend stack and supports secure REST APIs, dependency injection, middleware, OpenAPI, and production hosting.
- Alternatives: gRPC-only backend, desktop direct database access.
- Trade-offs: API boundary adds network and contract management, but protects the database and supports future clients.
- Maintainability: Backend contracts can serve desktop first and future mobile or integration clients later.

## ADR 007: Use PostgreSQL 17 as Primary Database

- Decision: Use PostgreSQL 17 as the system-of-record database.
- Reason: PostgreSQL is reliable, mature, and suitable for transactional healthcare workloads.
- Alternatives: SQL Server, MySQL, SQLite-only storage.
- Trade-offs: PostgreSQL requires operational expertise in self-hosted deployments, but provides strong data capabilities.
- Maintainability: A single primary database simplifies consistency and backup strategy for Version 1.

## ADR 008: Use EF Core as ORM

- Decision: Use Entity Framework Core for relational persistence.
- Reason: EF Core fits the .NET stack and supports maintainable data access with migrations and LINQ.
- Alternatives: Dapper, hand-written SQL, stored-procedure-first approach.
- Trade-offs: EF Core requires careful query review for performance, but improves productivity and consistency.
- Maintainability: Persistence mapping remains centralized and testable.

## ADR 009: Use SQLite for Local Cache

- Decision: Use SQLite for constrained local desktop caching.
- Reason: SQLite is lightweight, embedded, and suitable for local read cache scenarios.
- Alternatives: File-based cache, in-memory-only cache.
- Trade-offs: Local cache introduces freshness concerns, but improves responsiveness and resilience for approved scenarios.
- Maintainability: Cache data must remain rebuildable and governed by explicit policies.

## ADR 010: Use Redis for Distributed Cache

- Decision: Use Redis for distributed caching where deployment scale requires it.
- Reason: Redis supports shared cache behavior across backend instances and cloud deployments.
- Alternatives: In-memory server cache only, database-backed cache.
- Trade-offs: Redis adds operational dependency, but improves scalability and consistency for cached data.
- Maintainability: Redis usage must be abstracted and optional for smaller self-hosted deployments where approved.

## ADR 011: Use Hangfire for Background Jobs

- Decision: Use Hangfire for background processing.
- Reason: Background jobs are required for notifications, exports, scheduled maintenance, and asynchronous operations.
- Alternatives: Windows services, custom scheduler, cloud-native queues only.
- Trade-offs: Hangfire introduces job storage and dashboard considerations, but reduces custom infrastructure.
- Maintainability: Job logic should be idempotent and observable.

## ADR 012: Use Serilog for Structured Logging

- Decision: Use Serilog for application logging.
- Reason: Structured logs improve filtering, correlation, and production diagnostics.
- Alternatives: Basic framework logging only, custom logging framework.
- Trade-offs: Logging discipline is required to avoid sensitive data exposure.
- Maintainability: Shared logging standards reduce troubleshooting time.

## ADR 013: Use FluentValidation

- Decision: Use FluentValidation for boundary validation.
- Reason: It provides expressive, testable validation rules in the .NET ecosystem.
- Alternatives: Data annotations only, custom validation framework.
- Trade-offs: Adds a dependency, but improves consistency and testability.
- Maintainability: Validation rules can be organized by workflow and reused across boundaries.

## ADR 014: Use Swagger/OpenAPI

- Decision: Document REST APIs with Swagger/OpenAPI.
- Reason: API contracts must be visible, reviewable, and testable.
- Alternatives: Manual API documents only.
- Trade-offs: Generated documentation must still be curated for clarity.
- Maintainability: OpenAPI supports contract review and future client generation if approved.

## ADR 015: Use QuestPDF for PDF

- Decision: Use QuestPDF for PDF generation.
- Reason: Reports, receipts, and printable documents require maintainable PDF generation.
- Alternatives: HTML-to-PDF tools, commercial reporting suites.
- Trade-offs: QuestPDF requires explicit layout design, but avoids fragile browser rendering dependencies.
- Maintainability: PDF templates should be centralized and tested visually.

## ADR 016: Use ClosedXML for Excel

- Decision: Use ClosedXML for Excel export.
- Reason: Management and operational reports commonly require spreadsheet output.
- Alternatives: CSV-only export, OpenXML SDK directly.
- Trade-offs: ClosedXML adds library dependency, but improves developer productivity.
- Maintainability: Export layouts should be standardized to avoid inconsistent report files.

## ADR 017: Use MSIX and Microsoft Store

- Decision: Package and distribute the desktop client through MSIX and Microsoft Store.
- Reason: The product targets commercial Windows desktop distribution.
- Alternatives: MSI installer, ClickOnce, manual zip deployment.
- Trade-offs: Store policies and packaging requirements add release governance, but simplify user installation and updates.
- Maintainability: Automated packaging and version compatibility planning are required.

## ADR 018: Keep Desktop Away from Direct Database Access

- Decision: The desktop client must communicate through backend APIs, not direct PostgreSQL access.
- Reason: API boundaries centralize security, validation, audit, and business workflow enforcement.
- Alternatives: Desktop direct database connection.
- Trade-offs: API adds network dependency, but significantly improves security and maintainability.
- Maintainability: Future mobile, web, or integration clients can reuse backend contracts.

## ADR 019: Treat Audit Logging as a Platform Capability

- Decision: Audit logging must be a shared cross-cutting capability, not ad hoc module logic.
- Reason: Audit consistency is essential for security, compliance, and investigations.
- Alternatives: Module-specific audit tables and formats.
- Trade-offs: Shared audit design requires upfront schema and policy work, but prevents gaps.
- Maintainability: Common audit standards simplify review, retention, and reporting.

## ADR 020: Prepare for Future Multi-Hospital Without Implementing It in Version 1

- Decision: Version 1 supports a single hospital but avoids design choices that block future multi-hospital or SaaS models.
- Reason: Current scope must stay focused while preserving commercial expansion options.
- Alternatives: Implement full multi-tenancy now, ignore future multi-hospital needs.
- Trade-offs: Future readiness adds modest design discipline, but avoids premature tenant complexity.
- Maintainability: Hospital context and ownership boundaries should be considered early without overbuilding.

