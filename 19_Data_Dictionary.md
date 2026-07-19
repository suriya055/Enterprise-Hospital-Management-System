# Enterprise Hospital Management System
# 19 Data Dictionary

## Purpose

This document defines business concepts for architecture planning. It is not a database design and does not define tables, columns, SQL, EF Core mappings, DTOs, endpoints, controllers, repositories, or implementation code.

## Data Dictionary Principles

- Business concepts must use consistent language across desktop, API, reports, documentation, and training.
- Concept ownership must be clear.
- Relationships describe business meaning, not physical schema.
- Lifecycle definitions support workflow and audit planning.

Technical justification: Shared vocabulary reduces ambiguity across domain modeling, UX, testing, and stakeholder review.

Maintainability consideration: A business data dictionary helps future modules extend the system without redefining core terms.

Enterprise rationale: Enterprise hospital software must preserve consistent meaning across clinical, financial, operational, and administrative teams.

## Patient

- Definition: A person who receives or requests hospital services.
- Business Purpose: Anchor identity for appointments, visits, consultations, billing, prescriptions, lab results, and pharmacy activity.
- Business Owner: Patient Management.
- Lifecycle: Registered, updated, active, inactive, merged or resolved according to future duplicate policy.
- Relationships: Appointments, visits, consultations, prescriptions, lab orders, invoices, payments, audit logs.
- Important Business Rules: Duplicate avoidance is mandatory; patient history must remain traceable; sensitive data requires permission.
- Future Expansion: Patient portal, family grouping, consent management, national identifier integration.

## Doctor

- Definition: Authorized clinical provider who consults patients and may prescribe medicines or order tests.
- Business Purpose: Provide clinical services and own consultation decisions.
- Business Owner: Doctor Management.
- Lifecycle: Created, scheduled, active, unavailable, inactive.
- Relationships: Departments, appointments, queues, consultations, prescriptions, lab orders.
- Important Business Rules: Only authorized doctors can create clinical consultation and prescription records.
- Future Expansion: Credential tracking, roster optimization, multi-location practice.

## Department

- Definition: Organizational unit or service area within the hospital.
- Business Purpose: Group doctors, services, queues, appointments, reports, and operational settings.
- Business Owner: Settings.
- Lifecycle: Created, active, updated, inactive.
- Relationships: Doctors, appointments, queues, reports, settings.
- Important Business Rules: Departments referenced by history should be deactivated rather than removed.
- Future Expansion: Multi-site department hierarchy, specialty centers.

## Appointment

- Definition: Planned service reservation for a patient with a doctor, department, or service.
- Business Purpose: Coordinate future patient service and capacity.
- Business Owner: Appointments.
- Lifecycle: Requested, booked, rescheduled, checked in, cancelled, completed, no-show where policy applies.
- Relationships: Patient, doctor, department, queue, visit, billing.
- Important Business Rules: Reschedule and cancellation require reason; availability rules must be respected.
- Future Expansion: Online booking, recurring appointments, waitlist automation.

## Visit

- Definition: A patient service occurrence within the hospital.
- Business Purpose: Link front-desk, consultation, lab, pharmacy, billing, and reporting activity.
- Business Owner: Consultation or Patient Management depending on detailed design governance.
- Lifecycle: Created, active, clinically completed, financially completed, closed.
- Relationships: Patient, appointment, queue, consultation, invoice, lab order, prescription.
- Important Business Rules: Visit context must be clear before clinical or financial activity is recorded.
- Future Expansion: Inpatient admission, emergency visit, multi-service visit grouping.

## Queue

- Definition: Live operational ordering of patients awaiting service.
- Business Purpose: Manage patient flow and service prioritization.
- Business Owner: Queue Management.
- Lifecycle: Created, waiting, called, in service, skipped, transferred, completed, cancelled.
- Relationships: Patient, appointment, doctor, department, consultation.
- Important Business Rules: Priority changes require reason; duplicate active queue entries should be prevented.
- Future Expansion: Display boards, kiosk token, mobile queue status.

## Consultation

- Definition: Clinical encounter between doctor and patient.
- Business Purpose: Capture clinical assessment, diagnosis narrative, treatment plan, prescription, and lab order context.
- Business Owner: Consultation.
- Lifecycle: Started, in progress, completed, amended according to policy.
- Relationships: Patient, doctor, visit, prescription, lab order, invoice, audit logs.
- Important Business Rules: Clinical records must remain traceable; corrections require reason and audit.
- Future Expansion: Structured clinical templates, care plans, coding systems.

## Prescription

- Definition: Doctor-authored medicine instruction for a patient.
- Business Purpose: Communicate treatment instructions and enable pharmacy fulfillment.
- Business Owner: Prescription.
- Lifecycle: Created, printed, sent to pharmacy, partially dispensed, dispensed, corrected according to policy.
- Relationships: Consultation, patient, doctor, medicine, pharmacy dispense, invoice.
- Important Business Rules: Only authorized doctors create prescriptions; modifications require traceability.
- Future Expansion: Drug interaction checks, electronic prescribing, formulary control.

## Medicine

- Definition: Medicinal product or item dispensed through pharmacy.
- Business Purpose: Support prescribing, dispensing, stock control, and billing.
- Business Owner: Pharmacy and Inventory.
- Lifecycle: Added to catalog, active, updated, inactive, discontinued.
- Relationships: Prescription, inventory item, stock movement, pharmacy sale, invoice.
- Important Business Rules: Expired or inactive medicines must not be dispensed; substitutions require policy.
- Future Expansion: Formulary, generic mapping, controlled medicine governance.

## Laboratory Test

- Definition: Diagnostic test or panel offered by the laboratory.
- Business Purpose: Define test ordering, processing, billing, and reporting.
- Business Owner: Laboratory.
- Lifecycle: Created, active, updated, inactive.
- Relationships: Lab order, lab result, consultation, billing.
- Important Business Rules: Inactive tests should remain visible for historical results.
- Future Expansion: Test panels, reference ranges, external lab mapping.

## Laboratory Result

- Definition: Recorded outcome of a laboratory test.
- Business Purpose: Provide clinical diagnostic evidence.
- Business Owner: Laboratory.
- Lifecycle: Pending, entered, verified, released, amended, cancelled.
- Relationships: Patient, lab order, laboratory test, consultation, doctor, audit logs.
- Important Business Rules: Result amendments require audit; unverified results must be clearly distinguished.
- Future Expansion: Instrument integration, trend review, critical result alerts.

## Invoice

- Definition: Financial bill issued for services, products, or hospital charges.
- Business Purpose: Record patient financial obligation.
- Business Owner: Billing.
- Lifecycle: Draft, issued, partially paid, paid, adjusted, refunded, cancelled according to policy.
- Relationships: Patient, visit, consultation, lab order, pharmacy dispense, payment, adjustment.
- Important Business Rules: Financial corrections require reason; source clinical records are not edited through billing.
- Future Expansion: Insurance claims, package billing, corporate accounts.

## Payment

- Definition: Money received or recorded against an invoice.
- Business Purpose: Track settlement of patient financial obligations.
- Business Owner: Billing.
- Lifecycle: Recorded, confirmed, corrected, refunded according to policy.
- Relationships: Invoice, patient, cashier, receipt, audit logs.
- Important Business Rules: Payment corrections require authorization and traceability.
- Future Expansion: Payment gateway, split payments, reconciliation workflow.

## Inventory Item

- Definition: Stock-controlled item used by pharmacy, laboratory, or hospital operations.
- Business Purpose: Maintain stock visibility and movement traceability.
- Business Owner: Inventory.
- Lifecycle: Created, active, updated, inactive, discontinued.
- Relationships: Supplier, stock movement, medicine, pharmacy sale, lab supplies.
- Important Business Rules: Historical item references must remain valid; stock movements require reason.
- Future Expansion: Multi-location stock, item categorization, procurement automation.

## Supplier

- Definition: External organization or party that provides inventory items or medicines.
- Business Purpose: Support procurement, stock receipt, and vendor traceability.
- Business Owner: Inventory.
- Lifecycle: Created, active, updated, inactive.
- Relationships: Inventory item, stock receipt, purchase process in future scope.
- Important Business Rules: Supplier deactivation should not remove historical procurement references.
- Future Expansion: Purchase orders, supplier performance, contract pricing.

## Stock Movement

- Definition: Business event that changes stock quantity or stock state.
- Business Purpose: Provide traceability for receipts, issues, adjustments, transfers, expiries, and dispensing.
- Business Owner: Inventory.
- Lifecycle: Created, approved where required, posted, reversed or corrected according to policy.
- Relationships: Inventory item, medicine, pharmacy dispense, supplier, audit logs.
- Important Business Rules: Every movement must have a reason or source context; high-risk adjustments require approval.
- Future Expansion: Barcode-driven movement, warehouse transfer, cycle counts.

## Audit Log

- Definition: Immutable record of sensitive user or system activity.
- Business Purpose: Support accountability, compliance, investigation, and operational review.
- Business Owner: Audit Logs.
- Lifecycle: Created, retained, reviewed, archived, disposed according to retention policy.
- Relationships: User, module, entity reference, workstation or request context.
- Important Business Rules: Audit records must not be edited by ordinary workflows; access to audit records is restricted.
- Future Expansion: Investigation cases, anomaly detection, compliance export.

## Notification

- Definition: System or user-generated message requiring awareness or action.
- Business Purpose: Alert users about operational events, reminders, exceptions, and pending work.
- Business Owner: Notifications.
- Lifecycle: Created, delivered, read, acknowledged, expired, failed.
- Relationships: User, role, module event, background job.
- Important Business Rules: Notifications must not disclose unauthorized sensitive information.
- Future Expansion: Email, SMS, push, patient-facing notifications.

## Role

- Definition: Named collection of permissions representing job responsibility.
- Business Purpose: Simplify access assignment and governance.
- Business Owner: Role Management.
- Lifecycle: Created, active, updated, retired.
- Relationships: User, permission, audit logs.
- Important Business Rules: Role changes require audit; privileged roles require controlled administration.
- Future Expansion: Department-scoped roles, hospital-scoped roles, tenant-scoped roles.

## Permission

- Definition: Explicit authorization to perform an action in a module or workflow.
- Business Purpose: Control access to view, create, edit, delete, approve, export, and print operations.
- Business Owner: Role Management and Security Architecture.
- Lifecycle: Defined, assigned to roles, reviewed, retired.
- Relationships: Role, user through role assignment, module, audit logs.
- Important Business Rules: Export and print require separate permissions; approve is not implied by edit.
- Future Expansion: Policy-based authorization, attribute-based access control.

## User

- Definition: Staff or authorized person who signs into the system.
- Business Purpose: Establish accountability for actions and access.
- Business Owner: User Management.
- Lifecycle: Created, active, locked, deactivated, reactivated where policy permits.
- Relationships: Role, permission, audit log, notifications, module actions.
- Important Business Rules: Deactivated users cannot authenticate; historical actions remain linked.
- Future Expansion: External identity provider, MFA, staff directory sync.

## Hospital Setting

- Definition: Business configuration that controls hospital identity, policies, numbering, departments, and operational behavior.
- Business Purpose: Adapt the product to a specific hospital deployment.
- Business Owner: Settings.
- Lifecycle: Created, active, changed, retired or superseded.
- Relationships: Departments, modules, reports, numbering policies, audit logs.
- Important Business Rules: Setting changes must be permission-controlled and audited where operationally significant.
- Future Expansion: Tenant settings, feature flags, regional policy profiles.

