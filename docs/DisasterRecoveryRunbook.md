# Enterprise Hospital Management System — Disaster Recovery Runbook

## 1. Target Service Level Agreements (SLAs)
- **Recovery Time Objective (RTO)**: `< 15 Minutes`
- **Recovery Point Objective (RPO)**: `< 5 Minutes` (via WAL Archiving & Automated Snapshots)

---

## 2. Emergency Failover & Restoration Workflow

### Step 1: Declare Disaster Event
1. Incident Commander confirms loss of primary database or API host node.
2. Route traffic to secondary standby cluster via DNS failover.

### Step 2: Database Restoration
1. Identify the most recent validated database backup dump (`hospital_db_backup_*.sql`).
2. Run automated restoration script:
   ```powershell
   .\scripts\restore_database.ps1 -BackupFilePath "C:\Backups\HospitalDB\hospital_db_backup_20260719.sql"
   ```
3. Replay WAL archives up to point of failure.

### Step 3: Service Validation
1. Query `/health/ready` endpoint.
2. Verify all 14 database schemas (`auth`, `master`, `employee`, `patient`, `doctor`, `appointment`, `emr`, `laboratory`, `pharmacy`, `billing`, `inventory`, `reporting`, `notification`).
3. Verify test pass rate across Desktop Shell.
