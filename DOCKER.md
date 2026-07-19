# Enterprise Hospital Management System — Docker & Container Deployment Guide

## Production Multi-Container Topology (`docker-compose.yml`)

The platform includes a multi-container Docker Compose configuration that orchestrates API hosts, relational database, in-memory cache, background worker, and telemetry stack:

```yaml
version: '3.8'

services:
  hospital-api:        # ASP.NET Core API Host (Ports 5000/5001)
  hospital-postgres:   # PostgreSQL 16 DB (Port 5432)
  hospital-redis:      # Redis 7.2 In-Memory Cache (Port 6379)
  hospital-prometheus: # Prometheus Telemetry Scraper (Port 9090)
  hospital-grafana:    # Grafana Observability Console (Port 3000)
```

---

## Container Execution Commands

```powershell
# Start Container Stack in Background
docker-compose up -d

# View Running Containers
docker-compose ps

# Stop Stack & Retain Volumes
docker-compose down

# Rebuild API Image & Start
docker-compose up -d --build
```
