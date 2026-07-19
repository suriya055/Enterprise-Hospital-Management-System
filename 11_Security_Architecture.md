# Enterprise Hospital Management System
# 11 Security Architecture

## Security Principles

- Deny by default.
- Least privilege.
- Secure by design.
- Audit sensitive actions.
- Protect patient, clinical, financial, and staff data.
- Centralize policy enforcement.

## Authentication

- Users must authenticate before accessing protected features.
- Authentication must support account status checks, credential policy, session expiration, and revocation.
- Failed authentication attempts should be logged and monitored.
- Desktop client credential handling must avoid storing raw secrets.

Technical justification: Authentication is the first control protecting hospital data.

Maintainability consideration: Centralized authentication enables future multi-factor or single sign-on support.

## Authorization

- Authorization must be enforced at the API and application layers.
- Desktop UI may hide or disable unauthorized actions, but backend enforcement remains mandatory.
- Authorization checks should consider module, action, role, and future scope such as department or hospital.

Technical justification: UI-only authorization can be bypassed.

Maintainability consideration: Policy-based authorization can evolve without rewriting module workflows.

## RBAC

- Roles represent job responsibilities such as administrator, receptionist, doctor, pharmacist, lab technician, billing user, inventory manager, auditor, and manager.
- Permissions represent explicit capabilities.
- Users receive permissions through role assignment.
- Privileged role changes must be audited.
- Role design should avoid broad superuser usage in daily operations.

Technical justification: RBAC matches hospital staff responsibility patterns.

Maintainability consideration: Permission catalogs should be stable, reviewed, and documented.

## Audit Logs

- Audit logs must record sensitive access and business-critical changes.
- Audit records should include actor, action, timestamp, module, entity reference, workstation or request context, and relevant change summary.
- Audit logs must be protected from unauthorized modification.
- Audit review must itself be permission-controlled.

Technical justification: Auditability supports compliance, dispute investigation, and operational accountability.

Maintainability consideration: Audit logging should be a shared capability to avoid inconsistent module implementations.

## Encryption

- All network communication must use encrypted transport.
- Sensitive data at rest must be protected according to deployment model and jurisdiction.
- Local SQLite cache must not store unnecessary sensitive data, and any approved sensitive cache data must be protected.
- Backup files must be encrypted or stored in protected infrastructure.

Technical justification: Healthcare data has high privacy and misuse risk.

Maintainability consideration: Encryption policy should be operationally practical for self-hosted and cloud models.

## Secrets Management

- Secrets must not be committed to source control.
- Backend secrets should be supplied through secure environment-specific configuration.
- Cloud deployments should use managed secret storage where available.
- Self-hosted deployments require documented secret rotation and storage guidance.
- Desktop clients must not contain backend master secrets.

Technical justification: Secret leakage can compromise the full system.

Maintainability consideration: Clear secret boundaries reduce deployment mistakes.

## Logging

- Security-relevant events must be logged with structured context.
- Logs must not include passwords, tokens, raw secrets, or unnecessary clinical details.
- Diagnostic logs and audit logs must have distinct retention and access policies.
- Suspicious activity should be detectable through log review and future alerting.

Technical justification: Security monitoring depends on reliable event data.

Maintainability consideration: Privacy-conscious logging prevents logs from becoming a secondary data exposure.

## Session Management

- Sessions or tokens must have expiration rules.
- Revocation must be supported for deactivated users and high-risk events.
- Session renewal must balance usability and security.
- Workstation inactivity lock or re-authentication policy should be configurable.

Technical justification: Hospital workstations may be shared or located in semi-public areas.

Maintainability consideration: Session policies should be configurable by deployment without code changes.

## Rate Limiting

- Authentication attempts should be rate-limited or otherwise protected from abuse.
- High-cost APIs such as reports, search, and exports should have safeguards.
- Rate limits should account for self-hosted environments and trusted local networks while preserving abuse resistance.

Technical justification: Rate limiting protects availability and reduces brute-force risk.

Maintainability consideration: Limits should be configurable and observable so support teams can tune without code changes.

