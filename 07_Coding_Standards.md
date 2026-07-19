# Enterprise Hospital Management System
# 07 Coding Standards

## Purpose

This document defines implementation standards for future phases. It does not introduce application code in Phase 01.

## Naming Convention

- Use clear domain language from hospital workflows.
- Prefer names that describe business intent over technical mechanism.
- Avoid abbreviations unless they are established healthcare or technical terms.
- Module names must match approved business module names.
- Test names should describe behavior and expected outcome.

Technical justification: Consistent naming reduces cognitive load across a large enterprise system.

Maintainability consideration: Domain vocabulary should be reviewed with business stakeholders and preserved across UI, API, and documentation.

## Folder Convention

- Organize by layer and module ownership.
- Keep presentation, application, domain, and infrastructure responsibilities separate.
- Keep shared code small and intentionally governed.
- Avoid utility folders that collect unrelated behavior.

Technical justification: Folder structure should reinforce architecture rules.

Maintainability consideration: Future developers should understand where a change belongs without searching the entire codebase.

## Architecture Rules

- Domain logic belongs in the domain layer.
- Workflow orchestration belongs in the application layer.
- UI interaction belongs in WPF MVVM presentation components.
- API boundary logic belongs in the API layer.
- Persistence, cache, logging sinks, background jobs, and document generation belong in infrastructure.
- Business modules communicate through approved contracts.

Technical justification: Clear responsibility boundaries reduce accidental coupling.

Maintainability consideration: Architecture rules must be enforced through reviews and automated checks where practical.

## Dependency Rules

- Domain has no dependency on frameworks or infrastructure.
- Application depends inward on domain and outward only through abstractions.
- Infrastructure implements abstractions defined by inner layers.
- Desktop UI must not directly access database infrastructure.
- Cross-module data mutation must go through the owning module's application workflow.

Technical justification: Dependency inversion protects core business rules from technology churn.

Maintainability consideration: Violations should be treated as architecture defects, not style preferences.

## Exception Handling

- Use domain errors for expected business rule failures.
- Use validation results for invalid input.
- Use exceptions for unexpected technical failures.
- Never expose internal exception details to end users.
- Preserve diagnostic details in structured logs.
- Do not swallow failures without intentional recovery behavior.

Technical justification: Different failure types require different handling and user communication.

Maintainability consideration: Consistent error semantics make testing and support easier.

## Logging Rules

- Use structured logging through Serilog.
- Include correlation identifiers for API requests, background jobs, and desktop actions where appropriate.
- Log important business workflow transitions at suitable levels.
- Do not log passwords, tokens, secrets, or unnecessary sensitive clinical data.
- Separate diagnostic logging from audit logging.

Technical justification: Structured logs allow reliable filtering, aggregation, and incident analysis.

Maintainability consideration: Logging must remain useful without becoming noisy or privacy-invasive.

## Validation Rules

- Use FluentValidation for input and command validation at application boundaries.
- Enforce business invariants inside domain models and policies.
- Desktop forms should provide immediate, understandable validation feedback.
- API validation responses should follow the standard error model.
- Validation rules must be reusable where the same rule applies across UI and API flows.

Technical justification: Boundary validation improves user experience, while domain validation protects data integrity.

Maintainability consideration: Duplicated validation logic should be avoided unless presentation-specific feedback requires it.

## Comment Rules

- Prefer readable names and small units of behavior over explanatory comments.
- Use comments to explain non-obvious business rules, regulatory rationale, or technical trade-offs.
- Do not comment obvious implementation steps.
- Comments must be kept current when behavior changes.

Technical justification: Incorrect comments are worse than absent comments.

Maintainability consideration: Comments should preserve intent that cannot be expressed clearly in code structure.

## Documentation Rules

- Every module must have a concise module overview.
- Public application contracts must have usage expectations documented.
- Architecture-changing decisions must be captured as ADRs.
- Operational procedures must be written for deployment, backup, recovery, and support.
- Documentation must be reviewed as part of major feature delivery.

Technical justification: Enterprise systems require knowledge transfer across teams and time.

Maintainability consideration: Documentation should be close enough to the work that teams keep it current.

