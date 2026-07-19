# Enterprise Hospital Management System
# 18 Screen Inventory

## Purpose

This document defines the desktop screen inventory for architecture planning. It does not provide UI mockups, XAML, code, API endpoints, DTOs, controllers, repositories, or implementation details.

## Screen Design Principles

- Screens should support fast operational workflows and clear patient context.
- Screen access must be security-aware and driven by permissions.
- Each screen should have a clear module owner and business purpose.
- High-frequency screens should minimize unnecessary navigation.

Technical justification: A screen inventory gives UX, architecture, development, and testing teams a shared planning baseline.

Maintainability consideration: Screen ownership reduces duplicate screens and inconsistent workflows.

Enterprise rationale: Hospitals need predictable desktop experiences across shifts, roles, and departments.

## Authentication

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Login | Authenticate user into the desktop application. | All users | Application startup | Sign in, show authentication errors, route to dashboard. | MFA, SSO, device trust. |
| Password Recovery | Support controlled credential recovery. | Users, Administrator | Login | Request reset or administrative recovery. | Self-service recovery, identity verification. |
| Session Lock | Protect active workstation sessions. | All users | Inactivity or user action | Lock session, re-authenticate, sign out. | Policy-driven timeout by role or workstation. |

## Dashboard

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Role Dashboard | Provide role-specific operational overview. | All users | Login, sidebar | Show permitted summary widgets, pending actions, alerts. | Configurable dashboards, analytics tiles. |
| Operations Summary | Show hospital activity indicators. | Administrator, Hospital Owner | Dashboard | View queues, appointments, billing, lab, pharmacy, inventory summaries. | Real-time command center. |

## Patients

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Patient Search | Locate patient records. | Receptionist, Doctor, Billing Staff | Sidebar, quick search | Search, filter, open patient profile. | Fuzzy matching, duplicate risk scoring. |
| Patient Registration | Create patient identity. | Receptionist | Patient Search, quick action | Capture demographics, contacts, identifiers, consent indicators. | Document scanning, identity verification. |
| Patient Profile | View and maintain patient information. | Receptionist, Doctor, Billing Staff | Search results, workflow context | View summary, edit permitted fields, print registration summary. | Timeline view, family linking. |
| Duplicate Review | Resolve possible duplicate records. | Administrator, Receptionist | Registration, search | Compare patient candidates and route for resolution. | Merge workflow with approval. |

## Appointments

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Appointment Calendar | View scheduled appointments. | Receptionist, Doctor | Sidebar, dashboard | Calendar view, filters by doctor, department, date. | Multi-resource scheduling. |
| Book Appointment | Create appointment. | Receptionist | Calendar, patient profile | Select patient, doctor, service, date, slot. | Online booking integration. |
| Appointment Details | Review and manage appointment state. | Receptionist, Doctor | Calendar, patient profile | View, reschedule, cancel, print confirmation. | Waitlist and reminder history. |

## Doctors

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Doctor Directory | View doctors and availability. | Receptionist, Administrator | Sidebar, appointments | Search doctors, view department, specialization, availability. | Public scheduling profile. |
| Doctor Profile | Maintain doctor details. | Administrator, Doctor limited | Directory, settings | View and edit professional and schedule information. | Credential tracking. |
| Doctor Schedule | Manage availability. | Administrator, Doctor limited | Doctor Profile, appointments | Working hours, exceptions, capacity. | Roster optimization. |

## Queue

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Active Queue | Manage live queue. | Receptionist, Doctor | Sidebar, dashboard | View queue by doctor or department, call, skip, complete. | Display board integration. |
| Queue Entry | Create or update queue item. | Receptionist | Patient profile, appointments | Assign queue number, priority, service context. | Kiosk check-in. |
| Doctor Queue | Show doctor's waiting patients. | Doctor | Dashboard, sidebar | Open next patient, view status, start consultation. | Smart prioritization. |

## Consultation

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Consultation Workspace | Conduct clinical encounter. | Doctor | Doctor Queue, patient profile | Record notes, create prescription, order lab tests, complete visit. | Clinical templates. |
| Consultation History | Review previous encounters. | Doctor | Patient profile, consultation workspace | View authorized historical consultations. | Timeline and comparative views. |
| Follow-Up Planning | Plan next visit. | Doctor | Consultation workspace | Recommend follow-up and route to appointments. | Care plan management. |

## Prescription

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Prescription Editor | Create or correct prescription. | Doctor | Consultation workspace | Add medicines, dosage, duration, instructions. | Drug interaction warnings. |
| Prescription Viewer | View prescription details. | Doctor, Pharmacist, Patient-facing print user | Consultation, pharmacy, patient profile | View, print, route to pharmacy. | E-prescription. |
| Prescription Fulfillment Status | Track dispense state. | Doctor, Pharmacist | Prescription viewer, pharmacy | Show pending, partial, dispensed, exception state. | Patient medication history. |

## Laboratory

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Lab Order Entry | Request tests. | Doctor | Consultation workspace | Select tests, priority, notes. | Test bundles. |
| Lab Worklist | Manage active lab orders. | Laboratory Technician | Sidebar, dashboard | View pending tests, status, priority. | Sample tracking. |
| Lab Result Entry | Record results. | Laboratory Technician | Lab worklist | Enter results, notes, status. | Instrument import. |
| Lab Result Viewer | Review results. | Doctor, Laboratory Technician | Patient profile, consultation, lab worklist | View, print, release status. | Trend analysis. |

## Pharmacy

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Pharmacy Worklist | View prescriptions awaiting dispense. | Pharmacist | Sidebar, dashboard | Search prescriptions, filter pending items. | Priority and token display. |
| Dispense Medicine | Fulfill prescription. | Pharmacist | Pharmacy worklist | Select stock, record quantity, substitutions, dispense. | Barcode scanning. |
| Pharmacy Sale | Record approved sale. | Pharmacist | Sidebar, quick action | Select items, quantity, customer or patient context. | OTC policy automation. |
| Pharmacy Stock View | View medicine stock. | Pharmacist, Inventory Manager | Pharmacy, inventory | Check availability, batch, expiry. | Reorder suggestions. |

## Billing

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Billing Worklist | Find billable visits or sales. | Billing Staff | Sidebar, dashboard | Search pending bills, filter by patient or date. | Insurance queues. |
| Invoice Builder | Create bill. | Billing Staff | Worklist, patient profile | Review charges, discounts, taxes, totals. | Package billing. |
| Payment Entry | Record payment. | Billing Staff | Invoice Builder, invoice details | Capture payment, balance, receipt basis. | Payment gateway. |
| Invoice Details | Review financial state. | Billing Staff, Hospital Owner | Search, reports | View bill, payments, adjustments, print. | Statement generation. |
| Refund and Adjustment Review | Manage financial corrections. | Administrator, Billing Staff limited | Invoice details | Request, approve, or review adjustments. | Approval routing. |

## Inventory

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Item Catalog | Maintain inventory items. | Inventory Manager | Sidebar | Search, create, edit item definitions. | Supplier catalog import. |
| Stock Position | View stock levels. | Inventory Manager, Pharmacist | Inventory, pharmacy | View availability, reorder, expiry risk. | Multi-location stock. |
| Stock Movement | Record stock activity. | Inventory Manager | Stock position, quick action | Receive, issue, adjust, transfer, expire stock. | Purchase order linkage. |
| Reorder Review | Identify low stock. | Inventory Manager | Dashboard, inventory | View reorder candidates and priorities. | Automated procurement. |

## Reports

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Report Catalog | List available reports. | Authorized users | Sidebar | Select report by category and permission. | Favorites and scheduled reports. |
| Report Viewer | Review report results. | Authorized users | Report catalog | Apply filters, view results, print, export. | Interactive analytics. |
| Export History | Review generated exports. | Administrator, Auditor | Reports | Track report exports and status. | Delivery subscriptions. |

## Settings

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Hospital Settings | Maintain hospital identity and operational settings. | Administrator | Sidebar | Configure hospital profile and policies. | Multi-hospital settings. |
| Department Settings | Manage departments and service areas. | Administrator | Settings | Create, edit, deactivate departments. | Location hierarchy. |
| Numbering Policies | Configure business numbering rules. | Administrator | Settings | Manage patient, invoice, queue, and document numbering policy. | Tenant-specific numbering. |
| User Administration | Manage users. | Administrator | Settings, administration | Create, edit, deactivate users. | Staff directory integration. |
| Role Administration | Manage roles and permissions. | Administrator | Settings, administration | Assign permissions and review roles. | ABAC policy administration. |

## Audit

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Audit Search | Locate audit events. | Auditor, Administrator | Sidebar | Filter by date, actor, module, action, reference. | Investigation case view. |
| Audit Event Detail | Review event evidence. | Auditor | Audit search | View event context and change summary. | Correlation timeline. |
| Audit Export Review | Control audit exports. | Auditor, Administrator | Audit search | Export or print according to permission. | Compliance package generation. |

## Notifications

| Screen | Purpose | Primary User | Navigation Source | Major Functions | Future Expansion |
|---|---|---|---|---|---|
| Notification Center | View user notifications. | All users | Status bar, dashboard | View, acknowledge, open related workflow. | Cross-channel notification status. |
| Notification Rules | Configure notification behavior. | Administrator | Settings | Manage rule categories and recipients. | SMS, email, patient reminders. |

## Screen Governance

- Screens must not bypass module permissions.
- Screens that print or export sensitive data must check print and export permissions separately.
- Screens should use shared navigation, status, validation, and error behavior.
- Every screen must have testable workflow expectations before implementation.

Technical justification: Governance prevents duplicate screens, hidden privilege paths, and inconsistent user experiences.

Maintainability consideration: A stable screen inventory supports phased implementation and regression planning.

Enterprise rationale: Screen-level planning helps training, support, acceptance testing, and compliance review.

