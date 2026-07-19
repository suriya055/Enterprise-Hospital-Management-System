# Enterprise Hospital Management System — Database Architecture & Schema Guide

## Multi-Schema Isolation Architecture

The system utilizes PostgreSQL custom schemas to isolate subsystem domain tables within a single database (`enterprise_hospital_db`), preserving strict domain boundaries:

```text
enterprise_hospital_db
 ├── auth            # Authentication & RBAC (Users, Credentials, Sessions, Roles, Permissions)
 ├── master          # Hospital profiles, Departments, Buildings, Rooms, Specialties, Categories
 ├── employee        # Employees, Assignments, Licenses, Documents, Audit
 ├── patient         # Patients, MRN, Identifiers, Registration, Consents, Merges
 ├── doctor          # Doctor Profiles, Specializations, Privileges, Certifications
 ├── appointment     # Appointments, Slots, Waiting Lists, Series
 ├── emr             # Clinical Encounters, Vitals, Diagnoses, Prescriptions, Medical Orders
 ├── laboratory      # Lab Orders, Specimens, Barcodes, Results, Critical Alerts
 ├── pharmacy        # Pharmacy Orders, Verifications, Dispensing Records, Handovers
 ├── billing         # Billing Invoices, Line Items, Claims, Payments, Receipts
 ├── inventory       # Catalog Items, Stock Batches, Purchase Orders, Goods Receipts
 ├── reporting       # Clinical, Operational, Financial, Supply Chain KPI Read Projections
 └── notification    # Messages, Templates, Delivery Attempts, HL7/FHIR Integrations
```

---

## Migration Commands

```powershell
# Add EF Core Migration (from root directory)
dotnet ef migrations add Phase17_Operations --project src/Backend/Hospital.Infrastructure --startup-project src/Backend/Hospital.Api --context HospitalDbContext

# Apply Migrations to Database
dotnet ef database update --project src/Backend/Hospital.Infrastructure --startup-project src/Backend/Hospital.Api --context HospitalDbContext
```
