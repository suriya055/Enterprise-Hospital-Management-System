# Enterprise Hospital Management System — Operational Runbook

## Production Operations & Monitoring

### Standard Service Ports
- **ASP.NET Core API**: `https://localhost:5001` / `http://localhost:5000`
- **Swagger Documentation**: `https://localhost:5001/swagger`
- **Health Probes**: `https://localhost:5001/health/live` & `https://localhost:5001/health/ready`
- **Hangfire Job Console**: `https://localhost:5001/hangfire`
- **Prometheus Metrics**: `http://localhost:9090`
- **Grafana Dashboard**: `http://localhost:3000` (User: `admin`, Pass: `admin`)

---

## Daily Operational Procedures

1. **Database Backup Dump**:
   ```powershell
   .\scripts\backup_database.ps1 -BackupDirectory "C:\Backups\HospitalDB"
   ```

2. **Database Point-In-Time Restoration**:
   ```powershell
   .\scripts\restore_database.ps1 -BackupFilePath "C:\Backups\HospitalDB\hospital_db_backup_20260719.sql"
   ```

3. **Check Container Logs**:
   ```powershell
   docker-compose logs -f hospital-api
   ```
