# Platform Upgrade & Migration Guide

## Upgrading from Version 0.16.x to 0.17.0-release (Platform Operations Milestone)

### 1. Docker Container Topology Additions
Version 0.17.0 introduces Prometheus metrics collection and Grafana observability dashboards to the production Docker Compose stack. Update your local container stack by pulling new service images:
```powershell
docker-compose down
docker-compose up -d --build
```

### 2. Operational Health Check Probes
Ensure your load balancer or gateway monitors the new health check endpoints:
- Liveness Probe: `GET https://localhost:5001/health/live`
- Readiness Probe: `GET https://localhost:5001/health/ready`

### 3. Automated Backup & PITR Script Deployment
Deploy the PowerShell disaster recovery automation scripts from the repository to your database host:
- Backup Script: `scripts/backup_database.ps1`
- Restore Script: `scripts/restore_database.ps1`
- Runbook Reference: `docs/DisasterRecoveryRunbook.md`

### 4. Configuration & Environment Settings
Copy the updated `.env.example` keys for Prometheus scraping (`http://localhost:9090`) and Grafana monitoring (`http://localhost:3000`) to your operational `.env` file.
