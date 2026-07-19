# Enterprise Hospital Management System
# 16 Role Permission Matrix

## Purpose

This document defines the enterprise role-based access control planning matrix for Version 1. It is implementation-neutral and does not define code, endpoints, database schema, DTOs, controllers, repositories, or UI implementation.

## Permission Actions

- View: Read module data or open module screens.
- Create: Create new records or initiate new workflow items.
- Edit: Modify existing records according to business rules.
- Delete: Remove draft or non-historical records where policy permits; historical clinical, financial, inventory, and audit records should not be physically deleted.
- Approve: Authorize privileged actions, corrections, adjustments, verifications, or configuration changes.
- Export: Generate external files such as reports or spreadsheets.
- Print: Produce approved printed output such as receipts, prescriptions, reports, or summaries.

Technical justification: A standard action vocabulary allows permissions to remain consistent across desktop navigation, API authorization, audit review, and future modules.

Maintainability consideration: New modules should reuse the same action vocabulary before adding specialized permissions.

Enterprise rationale: Hospitals require predictable access governance across clinical, financial, administrative, and audit operations.

## Roles

- Administrator: System configuration, user administration, role governance, and operational supervision.
- Hospital Owner: Executive visibility across operations, finance, reports, and high-level administration.
- Receptionist: Front-desk workflows including patient registration, appointments, and queue operations.
- Doctor: Clinical consultation, prescription, and review of authorized patient clinical context.
- Laboratory Technician: Laboratory order processing, result entry, and lab workflow management.
- Pharmacist: Prescription dispensing, pharmacy sales, and pharmacy stock visibility.
- Billing Staff: Billing, payment, receipt, and approved financial workflow operations.
- Inventory Manager: Inventory catalog, stock movement, reorder, and stock control workflows.
- Auditor: Read-only review of audit, compliance, operational, and financial traceability.

## Permission Legend

- Yes: Permission is normally granted.
- Limited: Permission is granted with workflow, ownership, department, status, or approval constraints.
- Approval: Permission is granted only for approval or supervisory action.
- No: Permission is normally denied.

## Enterprise RBAC Matrix

| Module | Action | Administrator | Hospital Owner | Receptionist | Doctor | Laboratory Technician | Pharmacist | Billing Staff | Inventory Manager | Auditor |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Authentication | View | Yes | Yes | Yes | Yes | Yes | Yes | Yes | Yes | Limited |
| Authentication | Create | Limited | No | No | No | No | No | No | No | No |
| Authentication | Edit | Yes | No | No | No | No | No | No | No | No |
| Authentication | Delete | No | No | No | No | No | No | No | No | No |
| Authentication | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Authentication | Export | No | No | No | No | No | No | No | No | Limited |
| Authentication | Print | No | No | No | No | No | No | No | No | Limited |
| User Management | View | Yes | Limited | No | No | No | No | No | No | Limited |
| User Management | Create | Yes | No | No | No | No | No | No | No | No |
| User Management | Edit | Yes | No | No | No | No | No | No | No | No |
| User Management | Delete | Limited | No | No | No | No | No | No | No | No |
| User Management | Approve | Yes | Limited | No | No | No | No | No | No | No |
| User Management | Export | Yes | Limited | No | No | No | No | No | No | Limited |
| User Management | Print | Yes | Limited | No | No | No | No | No | No | Limited |
| Role Management | View | Yes | Limited | No | No | No | No | No | No | Limited |
| Role Management | Create | Yes | No | No | No | No | No | No | No | No |
| Role Management | Edit | Yes | No | No | No | No | No | No | No | No |
| Role Management | Delete | Limited | No | No | No | No | No | No | No | No |
| Role Management | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Role Management | Export | Yes | Limited | No | No | No | No | No | No | Limited |
| Role Management | Print | Yes | Limited | No | No | No | No | No | No | Limited |
| Patient Management | View | Yes | Limited | Yes | Limited | Limited | Limited | Limited | No | Limited |
| Patient Management | Create | Yes | No | Yes | Limited | No | No | No | No | No |
| Patient Management | Edit | Yes | No | Yes | Limited | No | No | Limited | No | No |
| Patient Management | Delete | Limited | No | No | No | No | No | No | No | No |
| Patient Management | Approve | Yes | No | No | No | No | No | No | No | No |
| Patient Management | Export | Yes | Limited | Limited | No | No | No | No | No | Limited |
| Patient Management | Print | Yes | Limited | Yes | Limited | Limited | Limited | Limited | No | Limited |
| Doctor Management | View | Yes | Yes | Yes | Limited | No | No | Limited | No | Limited |
| Doctor Management | Create | Yes | No | No | No | No | No | No | No | No |
| Doctor Management | Edit | Yes | No | No | Limited | No | No | No | No | No |
| Doctor Management | Delete | Limited | No | No | No | No | No | No | No | No |
| Doctor Management | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Doctor Management | Export | Yes | Limited | Limited | No | No | No | No | No | Limited |
| Doctor Management | Print | Yes | Limited | Yes | Limited | No | No | Limited | No | Limited |
| Appointments | View | Yes | Limited | Yes | Limited | No | No | Limited | No | Limited |
| Appointments | Create | Yes | No | Yes | Limited | No | No | Limited | No | No |
| Appointments | Edit | Yes | No | Yes | Limited | No | No | Limited | No | No |
| Appointments | Delete | Limited | No | Limited | No | No | No | No | No | No |
| Appointments | Approve | Yes | No | Limited | No | No | No | No | No | No |
| Appointments | Export | Yes | Limited | Limited | No | No | No | No | No | Limited |
| Appointments | Print | Yes | Limited | Yes | Limited | No | No | Limited | No | Limited |
| Queue Management | View | Yes | Limited | Yes | Limited | No | No | Limited | No | Limited |
| Queue Management | Create | Yes | No | Yes | No | No | No | Limited | No | No |
| Queue Management | Edit | Yes | No | Yes | Limited | No | No | Limited | No | No |
| Queue Management | Delete | Limited | No | Limited | No | No | No | No | No | No |
| Queue Management | Approve | Yes | No | Limited | No | No | No | No | No | No |
| Queue Management | Export | Yes | Limited | Limited | No | No | No | No | No | Limited |
| Queue Management | Print | Yes | Limited | Yes | Limited | No | No | No | No | Limited |
| Consultation | View | Yes | Limited | Limited | Yes | Limited | Limited | Limited | No | Limited |
| Consultation | Create | No | No | No | Yes | No | No | No | No | No |
| Consultation | Edit | Limited | No | No | Yes | No | No | No | No | No |
| Consultation | Delete | No | No | No | No | No | No | No | No | No |
| Consultation | Approve | Limited | No | No | Limited | No | No | No | No | No |
| Consultation | Export | Yes | Limited | No | Limited | No | No | No | No | Limited |
| Consultation | Print | Yes | Limited | Limited | Yes | No | No | Limited | No | Limited |
| Prescription | View | Yes | Limited | Limited | Yes | No | Yes | Limited | No | Limited |
| Prescription | Create | No | No | No | Yes | No | No | No | No | No |
| Prescription | Edit | Limited | No | No | Limited | No | No | No | No | No |
| Prescription | Delete | No | No | No | No | No | No | No | No | No |
| Prescription | Approve | Limited | No | No | Limited | No | No | No | No | No |
| Prescription | Export | Yes | Limited | No | Limited | No | No | No | No | Limited |
| Prescription | Print | Yes | Limited | Limited | Yes | No | Yes | Limited | No | Limited |
| Laboratory | View | Yes | Limited | Limited | Limited | Yes | No | Limited | No | Limited |
| Laboratory | Create | Yes | No | No | Yes | Limited | No | No | No | No |
| Laboratory | Edit | Yes | No | No | Limited | Yes | No | No | No | No |
| Laboratory | Delete | Limited | No | No | No | No | No | No | No | No |
| Laboratory | Approve | Yes | No | No | Limited | Limited | No | No | No | No |
| Laboratory | Export | Yes | Limited | No | Limited | Limited | No | No | No | Limited |
| Laboratory | Print | Yes | Limited | Limited | Limited | Yes | No | Limited | No | Limited |
| Pharmacy | View | Yes | Limited | Limited | Limited | No | Yes | Limited | Limited | Limited |
| Pharmacy | Create | Yes | No | No | No | No | Yes | Limited | Limited | No |
| Pharmacy | Edit | Yes | No | No | No | No | Yes | No | Limited | No |
| Pharmacy | Delete | Limited | No | No | No | No | Limited | No | No | No |
| Pharmacy | Approve | Yes | No | No | No | No | Limited | No | Limited | No |
| Pharmacy | Export | Yes | Limited | No | No | No | Limited | No | Limited | Limited |
| Pharmacy | Print | Yes | Limited | No | Limited | No | Yes | Limited | Limited | Limited |
| Billing | View | Yes | Yes | Limited | Limited | No | Limited | Yes | No | Limited |
| Billing | Create | Yes | No | Limited | No | No | Limited | Yes | No | No |
| Billing | Edit | Yes | No | No | No | No | No | Limited | No | No |
| Billing | Delete | Limited | No | No | No | No | No | No | No | No |
| Billing | Approve | Yes | Limited | No | No | No | No | Limited | No | No |
| Billing | Export | Yes | Yes | No | No | No | No | Limited | No | Limited |
| Billing | Print | Yes | Yes | Limited | No | No | Limited | Yes | No | Limited |
| Inventory | View | Yes | Limited | No | No | Limited | Limited | Limited | Yes | Limited |
| Inventory | Create | Yes | No | No | No | No | Limited | No | Yes | No |
| Inventory | Edit | Yes | No | No | No | No | Limited | No | Yes | No |
| Inventory | Delete | Limited | No | No | No | No | No | No | Limited | No |
| Inventory | Approve | Yes | Limited | No | No | No | Limited | No | Limited | No |
| Inventory | Export | Yes | Limited | No | No | No | Limited | No | Yes | Limited |
| Inventory | Print | Yes | Limited | No | No | No | Limited | No | Yes | Limited |
| Reports | View | Yes | Yes | Limited | Limited | Limited | Limited | Limited | Limited | Limited |
| Reports | Create | Yes | No | No | No | No | No | No | No | No |
| Reports | Edit | Yes | No | No | No | No | No | No | No | No |
| Reports | Delete | Limited | No | No | No | No | No | No | No | No |
| Reports | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Reports | Export | Yes | Yes | Limited | Limited | Limited | Limited | Limited | Limited | Limited |
| Reports | Print | Yes | Yes | Limited | Limited | Limited | Limited | Limited | Limited | Limited |
| Notifications | View | Yes | Limited | Yes | Yes | Yes | Yes | Yes | Yes | Limited |
| Notifications | Create | Yes | Limited | No | Limited | Limited | Limited | Limited | Limited | No |
| Notifications | Edit | Yes | No | Limited | Limited | Limited | Limited | Limited | Limited | No |
| Notifications | Delete | Limited | No | Limited | Limited | Limited | Limited | Limited | Limited | No |
| Notifications | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Notifications | Export | Yes | Limited | No | No | No | No | No | No | Limited |
| Notifications | Print | Yes | Limited | No | No | No | No | No | No | Limited |
| Settings | View | Yes | Limited | No | No | No | No | No | No | Limited |
| Settings | Create | Yes | No | No | No | No | No | No | No | No |
| Settings | Edit | Yes | No | No | No | No | No | No | No | No |
| Settings | Delete | Limited | No | No | No | No | No | No | No | No |
| Settings | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Settings | Export | Yes | Limited | No | No | No | No | No | No | Limited |
| Settings | Print | Yes | Limited | No | No | No | No | No | No | Limited |
| Audit Logs | View | Yes | Limited | No | No | No | No | No | No | Yes |
| Audit Logs | Create | No | No | No | No | No | No | No | No | No |
| Audit Logs | Edit | No | No | No | No | No | No | No | No | No |
| Audit Logs | Delete | No | No | No | No | No | No | No | No | No |
| Audit Logs | Approve | Yes | Limited | No | No | No | No | No | No | No |
| Audit Logs | Export | Yes | Limited | No | No | No | No | No | No | Limited |
| Audit Logs | Print | Yes | Limited | No | No | No | No | No | No | Limited |

## Permission Inheritance

- Permissions are additive within assigned roles unless an explicit deny policy is introduced by a later approved architecture decision.
- Users may hold multiple roles when business policy requires it.
- Module permission does not automatically grant access to sensitive sub-actions; for example, Billing View does not imply refund approval.
- Approve is a supervisory permission and should not be inferred from Create or Edit.
- Export and Print are separate because externalized data has additional privacy and compliance risk.
- View is required before Create, Edit, Approve, Export, or Print can be useful, but it should still be explicitly granted for audit clarity.
- Administrator has broad governance capability but still remains subject to audit and business rules.
- Auditor is primarily read-only and should not mutate business records.

Technical justification: Explicit permissions prevent hidden privilege escalation and support consistent enforcement at the API and desktop layers.

Maintainability consideration: Additive inheritance is simple to reason about and easier to test than complex role hierarchies.

Enterprise rationale: Hospitals need clear accountability for who can view, change, approve, print, and export sensitive data.

## Future Expansion

- Department-scoped permissions for users who should access only specific departments.
- Doctor-patient relationship restrictions for clinical data access.
- Hospital-scoped permissions for future multi-hospital operation.
- Tenant-scoped permissions for future SaaS deployment.
- Approval workflows for refunds, stock adjustments, prescription corrections, result verification, and permission changes.
- Temporary delegated access for leave coverage or emergency operations.
- Break-glass access with strict audit review for emergency clinical scenarios.

Technical justification: Future expansion should extend the permission model through scope and policy, not by duplicating roles.

Maintainability consideration: A stable permission vocabulary allows future ABAC or policy-based authorization without replacing RBAC.

Enterprise rationale: Access governance must grow with hospital complexity, regulatory expectations, and commercial product maturity.

