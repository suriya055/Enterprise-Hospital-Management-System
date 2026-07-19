# Security Checklist & Vulnerability Safeguards

## Platform Security Architecture Matrix

- [x] **Stateless JWT Authentication**: Signed with HMAC-SHA256, 15-minute access token lifespan, sliding refresh tokens.
- [x] **Fine-Grained RBAC Authorization**: Policy-driven authorization guards on API endpoints (`Permissions.cs`) and WPF UI controls (`PermissionGuard`).
- [x] **Secret Isolation**: All configuration keys use `.env` and `appsettings.json` placeholders. Secrets are excluded via `.gitignore`.
- [x] **Multi-Tenant Data Isolation**: EF Core global query filters for soft-delete (`!x.IsDeleted`) and schema isolation.
- [x] **Audit Trails**: Immutable change records for permissions, master data, employees, patients, doctors, appointments, EMR, laboratory, pharmacy, billing, inventory, reporting, and notifications.
- [x] **Compiler Security Analysis**: Microsoft Code Analysis NetAnalyzers and StyleCop enabled with zero warnings (`TreatWarningsAsErrors=true`).
- [x] **Transport Layer Security**: HTTPS enforced on port 5001 with TLS 1.2+ minimum cipher requirements.
