# Security Policy — Enterprise Hospital Management System

## Reporting Vulnerabilities

If you discover a security vulnerability within the platform, please do **NOT** open a public GitHub issue.

Send a detailed security report to your organization's security team:
> **Contact Email**: `[INSERT_YOUR_ORGANIZATIONS_SECURITY_EMAIL_HERE]` (e.g. `security@yourhospital.com`)

Include in your report:
- Subsystem & API endpoint affected
- Steps to reproduce the issue
- Potential impact assessment

---

## Security Safeguards Implemented
- **Authentication**: JWT Tokens with HMAC-SHA256 signatures, short-lived access tokens (15 mins), and sliding refresh tokens.
- **Authorization**: Fine-grained RBAC permissions enforced at API endpoints (`Permissions.cs`) and WPF UI ViewModels (`PermissionGuard`).
- **Data Privacy**: Audit logging for permission and entity changes, soft-delete query filters, and secret placeholder templates.
