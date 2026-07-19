# Enterprise Hospital Management System
# 02 Functional Requirements

## Requirement Format

Each feature is documented with description, inputs, outputs, actors, preconditions, and postconditions. Requirements remain implementation-neutral and do not define endpoints, DTOs, database tables, or UI code.

## Authentication

### User Sign In

- Description: Authenticate authorized users before they access the desktop application.
- Inputs: User identifier, credential, workstation context.
- Outputs: Authenticated session, user profile summary, assigned permissions.
- Actors: Hospital user, IT administrator.
- Preconditions: User account exists and is active.
- Postconditions: User session is established and security context is available to the application.

### User Sign Out

- Description: End the active user session and prevent further protected actions.
- Inputs: Active session.
- Outputs: Session termination confirmation.
- Actors: Any authenticated user.
- Preconditions: User is signed in.
- Postconditions: Session is invalidated and local sensitive state is cleared.

### Password Recovery

- Description: Allow authorized recovery or reset of credentials through controlled administrative policy.
- Inputs: User identity, verification evidence, reset request.
- Outputs: Reset instruction or administrator-approved credential reset.
- Actors: User, IT administrator.
- Preconditions: Recovery policy is configured.
- Postconditions: Credential is reset or recovery request is rejected with audit trail.

## User Management

### Create User

- Description: Register a staff user who can access the system.
- Inputs: Personal details, contact details, login identifier, assigned roles, employment status.
- Outputs: Created user profile.
- Actors: IT administrator, hospital administrator.
- Preconditions: Actor has user administration permission.
- Postconditions: User account exists with initial access state and audit record.

### Update User

- Description: Maintain user details and account status.
- Inputs: Updated profile details, status, role assignment changes.
- Outputs: Updated user profile.
- Actors: IT administrator, hospital administrator.
- Preconditions: User exists and actor has required permission.
- Postconditions: User record is updated and changes are audited.

### Deactivate User

- Description: Disable user access without deleting historical references.
- Inputs: User identity, deactivation reason.
- Outputs: Deactivated user status.
- Actors: IT administrator.
- Preconditions: User exists and is not already inactive.
- Postconditions: User cannot authenticate and historical records remain intact.

## Role Management

### Manage Roles

- Description: Define hospital roles aligned with responsibilities.
- Inputs: Role name, description, permission set.
- Outputs: Role definition.
- Actors: IT administrator, hospital administrator.
- Preconditions: Actor has role management permission.
- Postconditions: Role is available for assignment and audited.

### Assign Permissions

- Description: Grant or revoke controlled capabilities through RBAC.
- Inputs: Role, permission changes, justification.
- Outputs: Updated permission set.
- Actors: IT administrator.
- Preconditions: Role exists and permissions are part of approved catalog.
- Postconditions: New authorization behavior applies to assigned users.

## Patient Management

### Register Patient

- Description: Create a patient record for hospital services.
- Inputs: Patient demographics, contact details, identifiers, emergency contact, consent indicators.
- Outputs: Patient profile and hospital patient number.
- Actors: Receptionist, administrator.
- Preconditions: Duplicate search has been performed according to policy.
- Postconditions: Patient record is created and available for clinical and billing workflows.

### Update Patient Profile

- Description: Maintain patient demographic and contact information.
- Inputs: Updated patient information.
- Outputs: Updated patient profile.
- Actors: Receptionist, administrator, authorized clinical staff.
- Preconditions: Patient exists.
- Postconditions: Patient profile is updated with audit history.

### Search Patient

- Description: Locate patient records for appointments, visits, billing, and clinical review.
- Inputs: Patient number, name, phone, identifier, date of birth, or other approved search criteria.
- Outputs: Matching patient summaries.
- Actors: Authorized hospital users.
- Preconditions: Actor is authenticated and authorized.
- Postconditions: Matching records are displayed without exposing unauthorized details.

## Doctor Management

### Create Doctor Profile

- Description: Maintain doctors who provide consultation and clinical services.
- Inputs: Professional details, department, specialization, schedule rules, consultation fee metadata.
- Outputs: Doctor profile.
- Actors: Administrator.
- Preconditions: Actor has doctor administration permission.
- Postconditions: Doctor becomes available for scheduling and consultation workflows.

### Maintain Doctor Availability

- Description: Define working hours, appointment capacity, and unavailable periods.
- Inputs: Schedule, capacity, leave or exception dates.
- Outputs: Updated availability calendar.
- Actors: Administrator, authorized doctor.
- Preconditions: Doctor profile exists.
- Postconditions: Appointment and queue modules use updated availability.

## Appointments

### Book Appointment

- Description: Reserve a time or queue slot for patient consultation.
- Inputs: Patient, doctor, date, service type, priority, appointment notes.
- Outputs: Appointment confirmation.
- Actors: Receptionist, administrator.
- Preconditions: Patient and doctor exist; availability is open.
- Postconditions: Appointment is created and visible to queue and billing workflows.

### Reschedule Appointment

- Description: Move an appointment to another approved slot.
- Inputs: Existing appointment, new date or time, reason.
- Outputs: Updated appointment confirmation.
- Actors: Receptionist, administrator.
- Preconditions: Appointment exists and is eligible for rescheduling.
- Postconditions: Appointment schedule is changed and audit trail is recorded.

### Cancel Appointment

- Description: Cancel an appointment with a documented reason.
- Inputs: Appointment identity, cancellation reason.
- Outputs: Cancellation confirmation.
- Actors: Receptionist, administrator.
- Preconditions: Appointment exists and cancellation is allowed.
- Postconditions: Appointment is marked cancelled and downstream queue impact is handled.

## Queue Management

### Generate Queue Entry

- Description: Place a patient into the appropriate service queue.
- Inputs: Patient, appointment or walk-in visit, department, doctor, priority.
- Outputs: Queue number and status.
- Actors: Receptionist, queue coordinator.
- Preconditions: Patient exists and service context is valid.
- Postconditions: Patient is visible in active queue.

### Update Queue Status

- Description: Track patient movement through waiting, called, in consultation, completed, skipped, or cancelled states.
- Inputs: Queue entry, new status, reason where required.
- Outputs: Updated queue state.
- Actors: Receptionist, nurse, doctor, queue coordinator.
- Preconditions: Queue entry exists.
- Postconditions: Current patient flow status is updated and audited.

## Consultation

### Start Consultation

- Description: Begin a clinical encounter for a queued or appointed patient.
- Inputs: Patient, doctor, visit context.
- Outputs: Active consultation record.
- Actors: Doctor.
- Preconditions: Doctor is authorized; patient is ready for consultation.
- Postconditions: Consultation is open for clinical documentation.

### Record Clinical Notes

- Description: Capture complaints, history, observations, diagnosis notes, and treatment plan at high level.
- Inputs: Clinical notes, vitals reference, diagnosis text or coded references where approved.
- Outputs: Saved consultation documentation.
- Actors: Doctor.
- Preconditions: Consultation is active.
- Postconditions: Clinical documentation is attached to patient visit and protected by access control.

### Complete Consultation

- Description: Close the consultation and release downstream actions.
- Inputs: Completion status, follow-up recommendation.
- Outputs: Completed consultation.
- Actors: Doctor.
- Preconditions: Required clinical documentation is complete.
- Postconditions: Visit is closed or routed to prescription, laboratory, billing, or follow-up workflows.

## Prescription

### Create Prescription

- Description: Document medicines prescribed during consultation.
- Inputs: Patient, consultation, medicines, dosage, duration, instructions.
- Outputs: Prescription record.
- Actors: Doctor.
- Preconditions: Consultation exists and doctor is authorized.
- Postconditions: Prescription is available to pharmacy and patient record.

### Modify Prescription

- Description: Correct or update a prescription according to clinical policy.
- Inputs: Prescription identity, changes, reason.
- Outputs: Revised prescription.
- Actors: Doctor.
- Preconditions: Prescription exists and modification window or policy permits changes.
- Postconditions: Revised prescription is stored with prior state traceability.

## Laboratory

### Order Lab Test

- Description: Request laboratory tests for a patient.
- Inputs: Patient, consultation or visit context, requested tests, priority, clinical notes.
- Outputs: Lab order.
- Actors: Doctor, authorized clinical staff.
- Preconditions: Patient and visit context exist.
- Postconditions: Lab order is available to laboratory workflow and billing where applicable.

### Record Lab Result

- Description: Capture test results and status.
- Inputs: Lab order, result values or result document reference, technician notes, verification status.
- Outputs: Lab result record.
- Actors: Lab technician, pathologist or verifier where configured.
- Preconditions: Lab order exists.
- Postconditions: Result is available to authorized clinical users and audit trail is recorded.

## Pharmacy

### Dispense Medicine

- Description: Fulfill prescribed medicines from pharmacy stock.
- Inputs: Prescription, selected medicine stock, dispensed quantity, substitution reason if applicable.
- Outputs: Dispense record and stock movement.
- Actors: Pharmacist.
- Preconditions: Prescription exists; stock is available or exception is approved.
- Postconditions: Medicine is dispensed, inventory is updated, and billing impact is recorded.

### Manage Pharmacy Sales

- Description: Support approved non-prescription or over-the-counter sales where hospital policy permits.
- Inputs: Customer or patient context, medicine items, quantities, price information.
- Outputs: Sale record and receipt basis.
- Actors: Pharmacist, billing user.
- Preconditions: Product is active and stock is available.
- Postconditions: Sale is recorded and inventory is reduced.

## Billing

### Generate Bill

- Description: Create a patient bill from consultation, laboratory, pharmacy, and other approved charges.
- Inputs: Patient, visit, charge items, discounts, taxes where applicable.
- Outputs: Bill summary.
- Actors: Billing user, cashier.
- Preconditions: Billable services exist and actor has billing permission.
- Postconditions: Bill is created and available for payment.

### Record Payment

- Description: Capture payment against a bill.
- Inputs: Bill, payment amount, payment method, reference details.
- Outputs: Payment receipt basis and updated balance.
- Actors: Cashier, billing user.
- Preconditions: Bill exists and is payable.
- Postconditions: Payment is recorded, balance is updated, and audit trail is created.

### Manage Refund or Adjustment

- Description: Apply approved corrections to billing records.
- Inputs: Bill, adjustment amount, reason, approval reference.
- Outputs: Adjusted bill state.
- Actors: Billing supervisor, administrator.
- Preconditions: Adjustment policy is satisfied.
- Postconditions: Financial change is recorded with authorization and audit details.

## Inventory

### Manage Items

- Description: Maintain inventory item catalog for pharmacy and hospital supplies.
- Inputs: Item details, category, unit, reorder level, active status.
- Outputs: Item catalog entry.
- Actors: Inventory manager, pharmacist.
- Preconditions: Actor has inventory permission.
- Postconditions: Item is available for procurement, stock, and billing workflows.

### Record Stock Movement

- Description: Track stock receipts, issues, adjustments, transfers, and expiries.
- Inputs: Item, quantity, movement type, source, destination, reason.
- Outputs: Stock ledger entry.
- Actors: Inventory manager, pharmacist.
- Preconditions: Item exists and movement is allowed.
- Postconditions: Stock position is updated with traceability.

## Reports

### Generate Operational Reports

- Description: Provide authorized summaries of appointments, queues, consultations, laboratory, pharmacy, inventory, and billing operations.
- Inputs: Report type, date range, filters.
- Outputs: Report view, export, or printable document.
- Actors: Administrator, manager, authorized staff.
- Preconditions: User has report permission.
- Postconditions: Report is generated and access is logged where required.

### Export Reports

- Description: Produce approved PDF or Excel outputs for business use.
- Inputs: Report selection, filters, export format.
- Outputs: PDF or Excel document.
- Actors: Authorized reporting user.
- Preconditions: Report data is available and export is permitted.
- Postconditions: Export artifact is generated and traceable.

## Notifications

### Send System Notification

- Description: Notify users of operational events, approvals, reminders, or alerts.
- Inputs: Recipient, message type, message content, priority.
- Outputs: Notification delivery record.
- Actors: System, administrator.
- Preconditions: Notification rule or manual trigger is valid.
- Postconditions: Notification is available to recipient and delivery state is tracked.

## Settings

### Configure Hospital Settings

- Description: Maintain hospital identity, departments, service categories, financial rules, numbering policies, and operational preferences.
- Inputs: Setting category and values.
- Outputs: Updated configuration.
- Actors: Administrator.
- Preconditions: Actor has settings permission.
- Postconditions: Configuration takes effect according to change policy.

## Audit Logs

### Record Audit Event

- Description: Preserve traceability for sensitive and business-critical actions.
- Inputs: Actor, action, entity reference, timestamp, workstation, before-and-after summary where appropriate.
- Outputs: Immutable audit event.
- Actors: System.
- Preconditions: Audited action occurs.
- Postconditions: Audit event is available to authorized reviewers.

### Review Audit Logs

- Description: Allow authorized investigation of user and system activity.
- Inputs: Date range, actor, module, event type, entity reference.
- Outputs: Filtered audit log view.
- Actors: Auditor, administrator.
- Preconditions: Actor has audit review permission.
- Postconditions: Audit data is displayed without unauthorized alteration capability.

