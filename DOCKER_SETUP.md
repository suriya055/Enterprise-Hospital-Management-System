# Enterprise Hospital Management System — Docker Infrastructure Guide

This guide details how to build, run, and manage the containerized infrastructure for the **Enterprise Hospital Management System** using Docker Desktop and Docker Compose V2.

---

## 🚀 One-Command Execution

```powershell
# 1. Clone Repository (if not already done)
git clone https://github.com/suriya055/Enterprise-Hospital-Management-System.git
cd Enterprise-Hospital-Management-System

# 2. Launch Complete Container Stack (PostgreSQL, Redis, API Host, Prometheus, Grafana)
docker compose up -d
```

That's it! All 5 container services will build, launch in proper dependency sequence, perform health checks, and initialize automatically.

---

## 📊 Container Services & Access Endpoints

| Service Name | Container Name | Internal Port | Published Host Port | Health Check Probe |
| :--- | :--- | :--- | :--- | :--- |
| **ASP.NET Core API** | `hospital-api` | `5000` | `http://localhost:5000` | `http://localhost:5000/health` |
| **PostgreSQL 16 DB** | `hospital-postgres` | `5432` | `localhost:5432` | `pg_isready -U hospital_admin` |
| **Redis 7.2 Cache** | `hospital-redis` | `6379` | `localhost:6379` | `redis-cli ping` |
| **Prometheus Metrics** | `hospital-prometheus` | `9090` | `http://localhost:9090` | `http://localhost:9090/-/healthy` |
| **Grafana Dashboards** | `hospital-grafana` | `3000` | `http://localhost:3000` | `http://localhost:3000/api/health` |

- **Default Grafana Login**: Username: `admin` | Password: `admin`
- **Swagger API Documentation**: available only when the API runs with `ASPNETCORE_ENVIRONMENT=Development`.

---

## 🛠️ Docker Management Commands

### Check Container Status & Health
```powershell
docker compose ps
```

### View Live Container Logs
```powershell
# View logs from all services
docker compose logs -f

# View logs from API service only
docker compose logs -f hospital-api
```

### Rebuild API Image & Restart Stack
```powershell
docker compose up -d --build
```

### Stop Infrastructure & Retain Volumes
```powershell
docker compose down
```

### Stop Infrastructure & Wipe Named Data Volumes
```powershell
docker compose down -v
```

---

## 🏗️ Architecture & Network Topology

All containers communicate over an isolated bridge network (`hospital-network`) using service name resolution:
- API host connects to PostgreSQL via `Host=hospital-postgres:5432`
- API host connects to Redis via `hospital-redis:6379`
- Prometheus scrapes telemetry metrics from `http://hospital-api:5000/metrics`

Data persistence is guaranteed across container restarts using Docker named volumes (`postgres-data`, `redis-data`, `prometheus-data`, `grafana-data`).
