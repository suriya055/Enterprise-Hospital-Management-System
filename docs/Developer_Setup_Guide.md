# Developer Setup Guide

## Required Tools

- Windows 11 or supported Windows development workstation.
- .NET 8 SDK (8.0.422 or later patch release).
- Visual Studio 2022 with .NET desktop development and ASP.NET workloads.
- Docker Desktop.
- PostgreSQL client tooling where desired.

## Local Infrastructure

Use Docker Compose for local PostgreSQL and Redis:

```powershell
docker compose up -d
```

PostgreSQL defaults:

- Host: localhost
- Port: 5432
- Database: enterprise_hospital_db
- User: hospital_admin
- Password: SecurePassword123!

Redis defaults:

- Host: localhost
- Port: 6379

## Development Flow

1. Restore packages.
2. Build the full solution.
3. Start Docker infrastructure.
4. Run API.
5. Run desktop shell.
6. Run tests before committing.

No business modules should be added during Phase 02.
