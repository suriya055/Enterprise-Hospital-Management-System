# Enterprise Hospital Management System — Installation & Prerequisites Guide

## Prerequisites & Required Software

To install and run the **Enterprise Hospital Management System** on a clean Windows workstation, install the following software packages:

1. **.NET 8.0 SDK (v8.0.422 or higher)**:
   - [Download .NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Verify installation: `dotnet --version`
2. **PostgreSQL 16**:
   - [Download PostgreSQL 16](https://www.postgresql.org/download/windows/)
   - Default Port: `5432`
3. **Redis 7.2 (via WSL2 or Docker Container)**:
   - Default Port: `6379`
4. **Docker Desktop (Windows w/ WSL2 Backend)**:
   - [Download Docker Desktop](https://www.docker.com/products/docker-desktop/)

---

## One-Command Installation Steps

```powershell
# Step 1: Clone Repository
git clone https://github.com/your-org/enterprise-hospital.git
cd enterprise-hospital

# Step 2: Copy Environment Template
Copy-Item .env.example .env

# Step 3: Start Production Docker Container Stack (Postgres, Redis, Hangfire, Prometheus, Grafana)
docker-compose up -d

# Step 4: Restore Packages & Build Solution
dotnet restore EnterpriseHospital.sln
dotnet build EnterpriseHospital.sln

# Step 5: Run API Host
dotnet run --project src/Backend/Hospital.Api/Hospital.Api.csproj
```

The API host automatically applies database migrations and seeds default data. In the Docker configuration, check its health at `http://localhost:5000/health`. Swagger UI is enabled only in the `Development` environment.
