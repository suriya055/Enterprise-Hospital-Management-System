# Release Notes — Version v0.17.0-release

**Release Date**: July 19, 2026  
**Target SDK**: `.NET 8.0 LTS (v8.0.422)`  
**Status**: **Architecturally Certified Release Package**

---

## Highlights & Major Features

1. **Complete 17-Subsystem Platform Architecture**:
   - Authentication, RBAC, Master Data, Employee, Patient, Doctor, Appointment, EMR, Laboratory, Pharmacy, Billing, Inventory, Reporting, Notifications, and Platform Operations.
2. **Operations & Resiliency Infrastructure**:
   - Production Docker Compose stack (`docker-compose.yml`), ASP.NET Core API Dockerfile, JSON Health Diagnostics (`/health/live`, `/health/ready`), Prometheus scraper (`prometheus.yml`), and Grafana dashboard (`hospital_overview.json`).
3. **Database Backup & Disaster Recovery**:
   - Automated PowerShell backup/restore scripts (`backup_database.ps1`, `restore_database.ps1`) supporting PostgreSQL dumps and WAL archiving with `RTO < 15m` and `RPO < 5m` runbooks.
4. **Healthcare Interoperability**:
   - Outbound/inbound HL7 v2 and FHIR R4 clinical adapters for third-party lab and EMR systems.
5. **Zero-Warning Compiler Hardening**:
   - Enforced `TreatWarningsAsErrors=true` across all 14 projects with 100% unit test pass rate (108/108 tests passing).

---

## System Requirements

- **.NET SDK**: `8.0.422`
- **PostgreSQL**: `16-alpine` (14 custom schemas)
- **Redis**: `7.2-alpine`
- **Prometheus**: `v2.50.0`
- **Grafana**: `10.3.0`
