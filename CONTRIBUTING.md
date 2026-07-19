# Contributing Guidelines — Enterprise Hospital Management System

Thank you for contributing to the **Enterprise Hospital Management System**!

## Code Quality Standards & Guidelines

1. **Compiler Rule**: All projects enforce `TreatWarningsAsErrors=true`. Submissions with compilation warnings or errors will be rejected by CI.
2. **StyleCop Formatting**: Follow StyleCop Analyzers rules. Ensure all multi-line object and array initializers include trailing commas (`SA1413`).
3. **Unit Tests**: Add unit tests under `tests/Unit/Hospital.UnitTests/` for all new domain models, value objects, and application logic.
4. **Git Commits**: Use conventional commits (`feat:`, `fix:`, `docs:`, `refactor:`, `test:`).
5. **Pull Requests**: Submit PRs against the `main` branch. Ensure CI pipeline passes cleanly.
