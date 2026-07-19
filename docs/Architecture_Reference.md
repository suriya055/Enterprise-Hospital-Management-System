# Architecture Reference

## Approved Style

- Modular Monolith.
- Clean Architecture.
- Domain Driven Design.
- MVVM for desktop.
- REST API boundary.

## Dependency Rules

- Domain has no infrastructure or UI dependencies.
- Application depends on Domain and shared contracts.
- Infrastructure implements application and shared abstractions.
- API composes application and infrastructure.
- Desktop app composes shell, shared desktop services, and infrastructure.

## Phase 02 Boundary

Phase 02 contains foundation code only:

- Shell.
- MVVM primitives.
- Configuration.
- Logging.
- Error handling.
- Health checks.
- Empty DbContext.
- Test harnesses.

Authentication and business modules begin in later phases.
