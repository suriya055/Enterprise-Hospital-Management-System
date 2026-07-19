# Enterprise Hospital Management System
# 20 Navigation Map

## Purpose

This document defines the desktop navigation architecture for the WPF application at a planning level. It does not define XAML, views, code, controls, routes, endpoints, DTOs, controllers, repositories, or implementation details.

## Navigation Philosophy

- Navigation must be role-aware, workflow-first, and patient-context aware.
- High-frequency hospital workflows should be reachable with minimal steps.
- Users should always understand where they are, what context is active, and what actions are available.
- Navigation should guide users through approved workflows without hiding critical exceptions.

Technical justification: Desktop hospital users work under time pressure and need predictable movement between patient, queue, clinical, pharmacy, billing, and reporting contexts.

Maintainability consideration: A clear navigation model lets modules plug into the shell without creating inconsistent navigation behavior.

Enterprise rationale: Consistent navigation reduces training burden, operational errors, and support calls.

## Application Startup

1. Application launches.
2. Startup checks local configuration and connectivity state.
3. If no authenticated session exists, user is directed to Login.
4. If session is valid according to policy, user is directed to role dashboard.
5. Startup failures show safe operational messages and support correlation where available.

Technical justification: Startup must establish security and operational readiness before sensitive workflows open.

Maintainability consideration: Startup checks should remain centralized so deployment and support behavior is consistent.

Enterprise rationale: Hospitals require reliable workstation startup during daily operations.

## Login

- Login is the entry point for unauthenticated users.
- Successful login establishes user identity, role permissions, and initial navigation scope.
- Failed login communicates safe, non-sensitive error information.
- Password recovery or administrative reset is available according to policy.

## Dashboard

- Dashboard is the default authenticated landing area.
- Dashboard content is role-specific and permission-filtered.
- Receptionist may see appointments and queues.
- Doctor may see assigned queue and consultation tasks.
- Pharmacist may see pending prescriptions.
- Laboratory Technician may see lab worklist.
- Billing Staff may see pending bills.
- Inventory Manager may see stock alerts.
- Hospital Owner may see executive summaries.
- Auditor may see audit review shortcuts.

## Main Shell

The main shell provides the persistent desktop frame:

- Sidebar for module navigation.
- Top toolbar for context actions.
- Status bar for system and session state.
- Breadcrumb for location awareness.
- Main content region for active screen.
- Notification access point.
- Quick search and quick actions where permitted.

Technical justification: A stable shell reduces cognitive load and supports consistent authorization, status, and navigation behavior.

Maintainability consideration: Modules should integrate through shell navigation contracts rather than creating standalone navigation models.

Enterprise rationale: A common shell supports enterprise training, role-based workflows, and consistent support documentation.

## Sidebar

### Primary Groups

- Dashboard.
- Reception.
- Patients.
- Appointments.
- Queue.
- Consultation.
- Laboratory.
- Pharmacy.
- Billing.
- Inventory.
- Reports.
- Notifications.
- Settings.
- Audit.

### Security Behavior

- Modules unavailable to the user should be hidden or disabled according to approved UX policy.
- Disabled items should avoid revealing sensitive configuration or data.
- Permission changes should refresh navigation after session policy allows.

## Top Toolbar

The top toolbar contains actions relevant to the active screen and selected context:

- New.
- Save.
- Refresh.
- Search.
- Print.
- Export.
- Approve.
- Cancel.
- Help or support reference where approved.

Actions must be permission-aware and state-aware. Export and print must remain separate actions because they externalize data.

## Status Bar

The status bar should communicate:

- Signed-in user.
- Connection state.
- Active hospital context for future readiness.
- Background job or synchronization status.
- Current time where useful.
- Important warnings or system notices.

Technical justification: Operational status helps users understand whether delays or failures are local, network-related, or system-wide.

Maintainability consideration: Status messages should come from shared application services rather than module-specific ad hoc behavior.

Enterprise rationale: Visible status improves confidence during busy hospital operations.

## Breadcrumb

- Breadcrumb shows current module, screen, and selected business context where useful.
- Example hierarchy at planning level: Patients > Patient Profile > Appointment History.
- Breadcrumb is for orientation and controlled backward navigation.
- Breadcrumb should not allow bypassing workflow rules or permission checks.

## Quick Actions

Quick actions provide fast access to common work:

- Register Patient.
- Book Appointment.
- Add to Queue.
- Search Patient.
- Create Bill.
- Record Payment.
- Open Lab Worklist.
- Open Pharmacy Worklist.
- Generate Report.

Quick actions are filtered by role, permissions, active context, and workflow state.

## Module Navigation

### Reception

- Reception Dashboard.
- Patient Search.
- Patient Registration.
- Appointment Calendar.
- Active Queue.

### Clinical

- Doctor Dashboard.
- Doctor Queue.
- Consultation Workspace.
- Consultation History.
- Prescription Editor.
- Lab Order Entry.

### Laboratory

- Lab Worklist.
- Lab Result Entry.
- Lab Result Viewer.

### Pharmacy

- Pharmacy Worklist.
- Dispense Medicine.
- Pharmacy Sale.
- Pharmacy Stock View.

### Billing

- Billing Worklist.
- Invoice Builder.
- Payment Entry.
- Invoice Details.
- Refund and Adjustment Review.

### Inventory

- Item Catalog.
- Stock Position.
- Stock Movement.
- Reorder Review.

### Reports

- Report Catalog.
- Report Viewer.
- Export History.

### Administration

- User Administration.
- Role Administration.
- Hospital Settings.
- Department Settings.
- Numbering Policies.
- Notification Rules.

### Audit

- Audit Search.
- Audit Event Detail.
- Audit Export Review.

## Recent Items

- Recent items may include recently opened patients, appointments, bills, prescriptions, lab orders, reports, or inventory items.
- Recent items must be filtered by current permissions.
- Sensitive recent item labels should not expose unauthorized clinical or financial details.
- Recent items should clear or refresh when user signs out or permission state changes.

Technical justification: Recent items improve efficiency in desktop workflows where users repeatedly return to active records.

Maintainability consideration: Recent item logic should use common metadata rather than module-specific shortcuts.

Enterprise rationale: Staff can recover active work quickly without compromising privacy.

## Search

### Global Search

- Global search provides permission-aware discovery of patients, appointments, invoices, prescriptions, lab orders, reports, and inventory items.
- Search results must show only records the user can view.
- Search should prioritize exact identifiers and high-confidence matches.

### Module Search

- Module search applies module-specific filters and business constraints.
- High-volume searches should require date ranges or scoped filters where appropriate.

Technical justification: Search is central to hospital throughput and must balance speed, privacy, and precision.

Maintainability consideration: Search behavior should be standardized so modules do not invent incompatible filtering patterns.

Enterprise rationale: Reliable search reduces duplicate records, delays, and operational frustration.

## Dialogs

Dialogs are used for:

- Confirmation.
- Short focused forms.
- Reason capture.
- Approval decision.
- Warning or exception review.

Dialogs should not host long workflows. Long workflows should open full screens or dedicated panels.

## Settings Navigation

- Settings should be grouped by business configuration, security administration, operational policy, and system preferences.
- High-risk settings require permission checks and audit.
- Settings that affect active workflows should communicate effective timing and impact.

## Navigation Hierarchy

```text
Application Startup
  Login
    Main Shell
      Dashboard
      Reception
        Patient Search
        Patient Registration
        Appointment Calendar
        Active Queue
      Clinical
        Doctor Queue
        Consultation Workspace
        Prescription
        Lab Orders
      Laboratory
        Lab Worklist
        Result Entry
        Result Viewer
      Pharmacy
        Pharmacy Worklist
        Dispense
        Pharmacy Sale
        Stock View
      Billing
        Billing Worklist
        Invoice
        Payment
        Adjustment Review
      Inventory
        Item Catalog
        Stock Position
        Stock Movement
      Reports
        Report Catalog
        Report Viewer
      Notifications
        Notification Center
      Administration
        Users
        Roles
        Settings
      Audit
        Audit Search
        Audit Details
```

## Keyboard Navigation Philosophy

- Common actions should support keyboard access where appropriate.
- Focus order must follow business flow and visual order.
- Keyboard users must be able to complete high-frequency workflows without mouse dependency.
- Shortcut behavior should be consistent across modules.
- Destructive or approval actions should require deliberate confirmation.

Technical justification: Keyboard support improves speed for trained staff and accessibility for users who cannot rely on mouse interaction.

Maintainability consideration: Keyboard standards should be shell-level and component-level conventions rather than one-off screen behavior.

Enterprise rationale: Efficient keyboard navigation reduces service time at reception, billing, pharmacy, and clinical workstations.

## Module Transitions

- Patient Registration may transition to Appointment Booking, Queue Entry, Billing, or Patient Profile.
- Appointment Booking may transition to Queue Entry or Appointment Details.
- Queue may transition to Consultation, Billing, or cancellation flow.
- Consultation may transition to Prescription, Laboratory, Billing, or Follow-Up Planning.
- Prescription may transition to Pharmacy and Billing.
- Laboratory may transition to Billing, Result Viewer, Notification, or Consultation review.
- Pharmacy may transition to Billing and Inventory stock review.
- Billing may transition to Receipt Print, Patient Profile, Reports, or Adjustment Review.
- Inventory may transition to Reorder Review, Stock Movement, or Reports.
- Audit may transition only to permitted evidence review and export/print actions.

Transitions must preserve workflow state and permission checks.

## Security-Aware Navigation

- Navigation options are filtered by role and permission.
- Direct navigation to unauthorized screens must be blocked at application and API boundaries.
- Sensitive records opened from recent items, search, notifications, or deep links must re-check permission.
- Print and export actions must remain separately authorized.
- Audit review of navigation-sensitive actions should be available for high-risk modules.

Technical justification: Navigation is a common privilege escalation path if it relies only on hidden UI controls.

Maintainability consideration: Security-aware navigation should be centralized in the shell and authorization services.

Enterprise rationale: Hospitals must protect patient, clinical, financial, and staff data across all access paths.

## Future Scalability

- Navigation should support future multi-hospital context selection.
- Navigation groups should support mobile or web clients without redefining module ownership.
- Role dashboards should support configurable widgets.
- Search and recent items should support tenant and hospital scoping in future SaaS deployment.
- Navigation metadata should support feature flags and phased rollout.

Technical justification: Future multi-hospital and SaaS expansion will require scoped navigation without changing core module concepts.

Maintainability consideration: Navigation should be metadata-driven where appropriate while preserving clear architecture boundaries.

Enterprise rationale: A scalable navigation architecture supports commercial growth, customer-specific configuration, and future product lines.

