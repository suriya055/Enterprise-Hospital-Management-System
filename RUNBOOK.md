# Enterprise Hospital Management System — Operational Runbook

## Production Operations & Monitoring

### Standard Service Ports
- **ASP.NET Core API**: `http://localhost:5000`
- **Health Probe**: `http://localhost:5000/health`
- **Swagger Documentation**: available only when the API runs with `ASPNETCORE_ENVIRONMENT=Development`.
- **Hangfire Job Console**: `/hangfire` when enabled and mapped by the API host.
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
