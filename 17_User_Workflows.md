# Enterprise Hospital Management System
# 17 User Workflows

## Purpose

This document defines enterprise business workflows for the desktop Hospital Management System. It is implementation-neutral and does not define screens, code, endpoints, DTOs, database tables, controllers, repositories, or UI implementation.

## Workflow Principles

- Every workflow must preserve patient context, actor accountability, and auditability.
- Clinical, financial, inventory, and administrative workflows must respect module ownership.
- Exceptions must be visible to authorized users and recoverable through approved business actions.
- Workflow state transitions must be governed by permissions and business rules.

Technical justification: Hospital operations span multiple modules, so workflow consistency is as important as individual feature correctness.

Maintainability consideration: Workflow definitions reduce ambiguity before implementation and testing.

Enterprise rationale: Enterprise users need predictable processes across departments, roles, and shifts.

## Reception Workflow

### Purpose

Support front-desk handling of patient arrivals, inquiries, appointment lookup, and routing.

### Actor

Receptionist, Administrator.

### Preconditions

- User is authenticated.
- Reception user has front-desk permissions.
- Hospital settings and doctor schedules are configured.

### Trigger

Patient arrives, calls, or requests service.

### Step-by-Step Business Flow

1. Receptionist identifies whether the patient is new or existing.
2. Receptionist searches for the patient using approved search criteria.
3. Receptionist confirms patient identity and service need.
4. Receptionist checks appointment, doctor availability, or walk-in policy.
5. Receptionist creates or updates visit context as permitted.
6. Receptionist directs patient to appointment, queue, billing, laboratory, or information workflow.
7. System records relevant front-desk actions for traceability.

### Alternative Flow

- Existing appointment is found and patient is checked into the queue.
- Patient needs only billing, report collection, or pharmacy service and is routed directly.

### Exception Flow

- Duplicate patient candidates require careful confirmation before continuing.
- Doctor is unavailable, requiring reschedule, alternate doctor, or cancellation.
- User lacks permission and must escalate to Administrator.

### Postconditions

- Patient is registered, identified, routed, or advised.
- Relevant queue, appointment, or visit state is updated.

### Business Rules

- Patient identity must be verified before clinical or billing workflow begins.
- Front-desk users cannot alter clinical records.
- Cancellations and corrections require documented reasons.

### Dependencies

Patient Management, Appointments, Queue Management, Doctor Management, Billing, Settings, Audit Logs.

### Future Enhancements

Kiosk check-in, patient portal arrival confirmation, SMS reminders, queue display integration.

## Patient Registration Workflow

### Purpose

Create a reliable patient identity record.

### Actor

Receptionist, Administrator.

### Preconditions

- User has patient create permission.
- Duplicate search policy is available.

### Trigger

New patient requests hospital service.

### Step-by-Step Business Flow

1. Receptionist collects demographics, contact details, identifiers, emergency contact, and consent indicators.
2. Receptionist searches for possible existing records.
3. Receptionist resolves duplicate candidates according to policy.
4. Receptionist records required patient details.
5. Receptionist confirms information with the patient.
6. System creates the patient record and assigns hospital patient identity.
7. Receptionist prints or shares approved registration information where policy permits.

### Alternative Flow

- Existing record is found and updated instead of creating a duplicate.

### Exception Flow

- Required identity information is missing and registration is saved only according to approved temporary policy.
- Duplicate conflict requires Administrator review.

### Postconditions

- Patient identity exists and can be used by appointment, queue, consultation, billing, lab, and pharmacy workflows.

### Business Rules

- Duplicate avoidance is mandatory.
- Historical patient references must not be broken by profile corrections.
- Sensitive patient data is visible only to authorized users.

### Dependencies

Patient Management, Settings, Audit Logs, Role Management.

### Future Enhancements

Identity document verification, family linking, consent versioning, national identifier validation.

## Appointment Booking Workflow

### Purpose

Reserve consultation or service time for a patient.

### Actor

Receptionist, Administrator, authorized Doctor.

### Preconditions

- Patient exists.
- Doctor or service schedule is available.
- User has appointment create permission.

### Trigger

Patient requests appointment or follow-up is recommended.

### Step-by-Step Business Flow

1. User selects patient.
2. User selects department, doctor, service type, and preferred date.
3. System presents available schedule options based on configured rules.
4. User selects slot and records relevant notes.
5. User confirms appointment details with patient.
6. System creates appointment and assigns status.
7. Appointment becomes available for queue, billing, and reporting workflows.

### Alternative Flow

- Follow-up appointment is created from consultation context.
- Walk-in policy routes patient directly to queue rather than appointment.

### Exception Flow

- Slot becomes unavailable before confirmation.
- Doctor schedule is missing or blocked.
- Appointment limit is reached and requires alternate selection or approval.

### Postconditions

- Appointment is booked, rescheduled, cancelled, or waitlisted according to policy.

### Business Rules

- Appointment status changes require traceability.
- Cancellations and reschedules require reasons.
- Double booking is allowed only if policy explicitly permits it.

### Dependencies

Patient Management, Doctor Management, Queue Management, Billing, Notifications, Settings.

### Future Enhancements

Online booking, waitlist automation, reminder campaigns, recurrence rules.

## Queue Management Workflow

### Purpose

Manage live patient flow for consultations and services.

### Actor

Receptionist, Queue Coordinator, Doctor, Billing Staff where permitted.

### Preconditions

- Patient exists.
- Queue rules are configured.
- User has queue permissions.

### Trigger

Patient arrives for appointment or walk-in service.

### Step-by-Step Business Flow

1. User selects patient and service context.
2. User confirms doctor, department, priority, and appointment link if available.
3. System assigns queue position according to rules.
4. Queue status changes as patient waits, is called, enters service, completes, skips, or cancels.
5. Doctor or service staff opens relevant queue item.
6. System records status transitions for operational reporting.

### Alternative Flow

- Emergency or priority patient is inserted according to approved priority policy.
- Patient is transferred to another queue.

### Exception Flow

- Patient leaves before service and queue item is marked skipped or cancelled.
- Duplicate active queue item is detected and must be resolved.

### Postconditions

- Patient flow status is accurate and visible to authorized users.

### Business Rules

- Queue status must follow approved transition rules.
- Priority changes require reason capture.
- Queue completion may trigger downstream consultation, billing, lab, or pharmacy workflow.

### Dependencies

Patient Management, Appointments, Doctor Management, Consultation, Notifications, Reports.

### Future Enhancements

Display boards, token printing, mobile status notifications, kiosk integration.

## Doctor Consultation Workflow

### Purpose

Capture clinical encounter information and route downstream actions.

### Actor

Doctor.

### Preconditions

- Doctor is authenticated and authorized.
- Patient and visit or queue context exist.
- Consultation can be started according to workflow state.

### Trigger

Doctor begins consultation for patient.

### Step-by-Step Business Flow

1. Doctor opens patient consultation context from queue, appointment, or patient record.
2. Doctor reviews authorized patient history and current visit context.
3. Doctor records complaints, observations, diagnosis notes, and treatment plan.
4. Doctor creates prescription and lab orders if required.
5. Doctor recommends follow-up or additional service where needed.
6. Doctor completes consultation.
7. System routes outputs to prescription, laboratory, billing, reports, and audit as appropriate.

### Alternative Flow

- Doctor saves consultation as incomplete according to policy.
- Doctor refers patient to another doctor or department.

### Exception Flow

- Patient context mismatch requires workflow stop and correction.
- Doctor lacks permission for selected action.
- Required clinical documentation is incomplete at completion.

### Postconditions

- Consultation is completed, pending, or escalated according to policy.

### Business Rules

- Clinical records cannot be physically deleted.
- Prescription and lab orders must remain traceable to consultation context.
- Corrections require reason and audit history.

### Dependencies

Patient Management, Doctor Management, Queue Management, Prescription, Laboratory, Billing, Audit Logs.

### Future Enhancements

Clinical templates, structured diagnosis coding, referrals, care plans, clinical decision support subject to governance.

## Prescription Workflow

### Purpose

Document medicines and instructions prescribed by a doctor.

### Actor

Doctor, Pharmacist for fulfillment view.

### Preconditions

- Consultation exists.
- Doctor has prescription create permission.
- Medicine catalog is available where applicable.

### Trigger

Doctor determines medicine treatment is required.

### Step-by-Step Business Flow

1. Doctor selects or records prescribed medicine.
2. Doctor defines dosage, duration, frequency, and instructions.
3. Doctor reviews prescription for completeness.
4. System saves prescription linked to patient and consultation.
5. Prescription becomes available for printing and pharmacy fulfillment.

### Alternative Flow

- Prescription is modified within approved correction policy.
- Medicine is prescribed as free text where catalog policy permits.

### Exception Flow

- Medicine is unavailable in pharmacy stock, requiring pharmacist communication or substitution policy.
- Prescription correction requires reason and audit trail.

### Postconditions

- Prescription is available to patient record, pharmacy, billing, and reports according to permissions.

### Business Rules

- Only authorized doctors create prescriptions.
- Pharmacists cannot alter clinical prescription intent unless substitution policy permits documented action.
- Prescription history must remain traceable.

### Dependencies

Consultation, Pharmacy, Inventory, Billing, Audit Logs.

### Future Enhancements

Drug interaction checks, formulary rules, e-prescription, allergy warnings.

## Laboratory Workflow

### Purpose

Manage laboratory test orders, result entry, verification, and result access.

### Actor

Doctor, Laboratory Technician, authorized verifier.

### Preconditions

- Patient and visit context exist.
- Test catalog and billing rules are configured.
- User has laboratory permissions.

### Trigger

Doctor orders laboratory tests or lab staff receives an order.

### Step-by-Step Business Flow

1. Doctor creates lab order from consultation or approved visit context.
2. Lab order appears in laboratory worklist.
3. Laboratory Technician processes sample or test according to hospital procedure.
4. Technician records result values, notes, and status.
5. Authorized user verifies or releases result where policy requires.
6. Result becomes available to doctor and authorized users.
7. Billing and reports reflect lab activity as configured.

### Alternative Flow

- Lab order is cancelled before processing according to policy.
- Result is amended with documented reason.

### Exception Flow

- Sample rejected or insufficient.
- Test cannot be performed and requires cancellation or external referral.
- Critical result requires notification workflow.

### Postconditions

- Lab result is pending, completed, verified, released, cancelled, or amended.

### Business Rules

- Result changes must be audited.
- Unverified results must be visibly distinguished from verified results.
- Lab access is limited by role and clinical need.

### Dependencies

Consultation, Billing, Reports, Notifications, Audit Logs, Settings.

### Future Enhancements

Instrument integration, LIS integration, reference range management, critical result escalation.

## Pharmacy Workflow

### Purpose

Dispense prescribed medicines and manage pharmacy sales.

### Actor

Pharmacist, Billing Staff where permitted, Inventory Manager where stock visibility is required.

### Preconditions

- Prescription or approved sale context exists.
- Pharmacy stock is available or exception policy applies.
- User has pharmacy permissions.

### Trigger

Patient presents prescription or requests approved pharmacy sale.

### Step-by-Step Business Flow

1. Pharmacist locates prescription or creates approved sale context.
2. Pharmacist reviews medicine, dosage, quantity, and availability.
3. Pharmacist selects stock according to expiry and batch policy.
4. Pharmacist dispenses medicine or records exception.
5. System records stock movement and billing impact.
6. Pharmacist prints or provides approved dispense documentation.

### Alternative Flow

- Substitute medicine is dispensed according to policy.
- Partial dispense is recorded when full stock is unavailable.

### Exception Flow

- Medicine is out of stock.
- Prescription appears invalid or expired and requires doctor clarification.
- Stock mismatch requires inventory review.

### Postconditions

- Dispense record, stock position, and billing state are updated.

### Business Rules

- Dispensing must preserve prescription traceability.
- Stock movement must be recorded for every dispense.
- Controlled substitutions require reason and permission.

### Dependencies

Prescription, Inventory, Billing, Reports, Audit Logs.

### Future Enhancements

Barcode scanning, expiry alerts, formulary controls, supplier replenishment integration.

## Billing Workflow

### Purpose

Generate bills, record payments, and manage financial corrections.

### Actor

Billing Staff, Cashier, Administrator, Hospital Owner for review.

### Preconditions

- Billable service, product, consultation, lab, or pharmacy activity exists.
- Billing rules and payment methods are configured.
- User has billing permissions.

### Trigger

Patient requires payment, final bill, receipt, refund, or adjustment.

### Step-by-Step Business Flow

1. Billing user selects patient and visit or sale context.
2. System presents billable items from approved modules.
3. Billing user reviews charges, discounts, and payable amount.
4. Billing user creates bill and records payment when received.
5. System updates balance, receipt state, and financial reporting data.
6. User prints receipt or bill where required.

### Alternative Flow

- Partial payment is recorded.
- Bill is adjusted with approval.
- Refund is processed according to policy.

### Exception Flow

- Billable item is disputed and requires supervisor review.
- Payment reference is invalid.
- Adjustment exceeds threshold and requires approval.

### Postconditions

- Bill is unpaid, partially paid, paid, adjusted, refunded, or cancelled according to policy.

### Business Rules

- Financial corrections require reason and audit trail.
- Refunds and high-value adjustments require approval.
- Billing users cannot alter clinical source records.

### Dependencies

Patient Management, Consultation, Laboratory, Pharmacy, Inventory, Reports, Audit Logs, Settings.

### Future Enhancements

Insurance, corporate billing, payment gateways, tax jurisdiction expansion.

## Inventory Workflow

### Purpose

Maintain item catalog and stock movement accuracy.

### Actor

Inventory Manager, Pharmacist for pharmacy stock, Administrator.

### Preconditions

- User has inventory permissions.
- Item catalog and units are configured.

### Trigger

Stock is received, issued, adjusted, transferred, expired, or reviewed.

### Step-by-Step Business Flow

1. Inventory user identifies item and stock location.
2. User records movement type and quantity.
3. User provides source, destination, supplier, batch, expiry, or reason where required.
4. System updates stock position and movement history.
5. Exceptions or approvals are routed where policy requires.
6. Reports and reorder visibility are updated.

### Alternative Flow

- Stock adjustment requires approval.
- Expired stock is isolated or written off according to policy.

### Exception Flow

- Negative stock would occur and is blocked unless approved by policy.
- Batch or expiry data is missing for controlled items.
- Physical count differs from system count and requires investigation.

### Postconditions

- Stock position is accurate and movement is traceable.

### Business Rules

- Every stock movement requires a reason or source context.
- Expired stock must not be dispensed.
- High-risk adjustments require approval and audit.

### Dependencies

Pharmacy, Laboratory, Billing, Reports, Audit Logs, Settings.

### Future Enhancements

Purchase orders, supplier management, barcode inventory, warehouse transfer management.

## Reports Workflow

### Purpose

Provide authorized operational, clinical, financial, inventory, and audit reporting.

### Actor

Hospital Owner, Administrator, Manager, Auditor, authorized module users.

### Preconditions

- User has report permissions.
- Report definitions and filters are configured.

### Trigger

User requests report view, export, or print.

### Step-by-Step Business Flow

1. User selects report category and report type.
2. User enters date range and filters.
3. System validates access and filter constraints.
4. System generates report view or schedules report generation where long-running.
5. User reviews results.
6. User exports or prints if permitted.

### Alternative Flow

- Large report is processed as background job.
- User saves approved filter set for repeated use.

### Exception Flow

- Date range is too broad and must be narrowed.
- User lacks export permission.
- Report generation fails and support correlation details are provided.

### Postconditions

- Report is viewed, exported, printed, scheduled, or rejected according to policy.

### Business Rules

- Reports must respect RBAC and privacy rules.
- Exporting sensitive data requires separate permission.
- Report access may be audited.

### Dependencies

All business modules, Hangfire, QuestPDF, ClosedXML, Audit Logs.

### Future Enhancements

Dashboards, scheduled delivery, analytics warehouse, regulatory reporting.

## Administration Workflow

### Purpose

Manage users, roles, settings, doctor schedules, departments, and system configuration.

### Actor

Administrator, Hospital Owner for approval or review.

### Preconditions

- User has administration permissions.
- Configuration change policy is defined.

### Trigger

Operational setup, staff change, policy update, or configuration correction is required.

### Step-by-Step Business Flow

1. Administrator selects administration area.
2. Administrator reviews current configuration.
3. Administrator creates or changes users, roles, settings, schedules, or reference data.
4. System validates impact and required approvals.
5. Administrator confirms change.
6. System applies change according to effective timing policy.
7. Audit record captures administrative action.

### Alternative Flow

- Change is saved as pending approval.
- Configuration is scheduled for later effective date.

### Exception Flow

- Change would remove all administrator access and is blocked.
- Setting conflicts with active workflow and requires resolution.

### Postconditions

- Administrative configuration is updated, rejected, pending, or scheduled.

### Business Rules

- Privileged changes require audit.
- Role and permission changes require controlled review.
- Business settings must not be confused with technical secrets.

### Dependencies

User Management, Role Management, Settings, Doctor Management, Audit Logs.

### Future Enhancements

Approval workflows, feature flags, tenant administration, configuration templates.

## Audit Review Workflow

### Purpose

Support authorized investigation of user actions and sensitive changes.

### Actor

Auditor, Administrator, Hospital Owner where permitted.

### Preconditions

- User has audit view permission.
- Audit logs exist for selected period.

### Trigger

Compliance review, incident investigation, dispute, or operational audit.

### Step-by-Step Business Flow

1. Auditor opens audit review.
2. Auditor applies filters such as date range, actor, module, action, or entity reference.
3. System presents immutable audit events.
4. Auditor reviews event details and correlation context.
5. Auditor exports or prints audit evidence only if permitted.
6. Audit review activity is itself traceable where policy requires.

### Alternative Flow

- Auditor escalates suspicious activity to Administrator or management.

### Exception Flow

- Audit data is outside retention window.
- User lacks permission to view selected audit category.

### Postconditions

- Audit evidence is reviewed, exported, printed, or escalated according to policy.

### Business Rules

- Audit records cannot be edited by ordinary users.
- Export of audit records is restricted.
- Audit review must not expose unnecessary sensitive data.

### Dependencies

Audit Logs, Security Architecture, Reports, Settings.

### Future Enhancements

Anomaly detection, external compliance exports, retention automation, investigation case management.

## Notifications Workflow

### Purpose

Deliver operational alerts, reminders, and system messages.

### Actor

System, Administrator, authorized module users.

### Preconditions

- Notification rules are configured.
- Recipient users or roles exist.

### Trigger

Appointment event, queue event, lab result event, inventory threshold, billing event, administrative event, or manual notification.

### Step-by-Step Business Flow

1. Source module raises notification need.
2. Notification rule determines recipient, message type, and priority.
3. System creates notification record.
4. Recipient views notification in application context.
5. Recipient acknowledges or acts on notification where required.
6. System records delivery or action state.

### Alternative Flow

- Notification is scheduled for later delivery.
- Notification is routed to role group rather than individual user.

### Exception Flow

- Recipient no longer active and notification is rerouted or retained.
- Background job fails and retry policy applies.

### Postconditions

- Notification is delivered, pending, acknowledged, expired, or failed.

### Business Rules

- Notifications must not expose unauthorized sensitive data.
- Critical notifications require clear priority.
- Notification failures must be observable.

### Dependencies

Appointments, Queue Management, Laboratory, Inventory, Billing, Hangfire, Audit Logs.

### Future Enhancements

Email, SMS, push notifications, patient reminders, escalation rules.

