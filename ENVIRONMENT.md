# Enterprise Hospital Management System — Environment Configuration Reference

## Supported Environments

- `Development`: Used for local developer workstations (Visual Studio, VS Code). Enables Swagger UI and in-memory fallback options.
- `Production`: Hardened production environment. Requires PostgreSQL connection string, Redis cache, JWT signing key, and TLS certificates.

---

## Configuration Variable Reference

| Environment Variable | Description | Default Development Value |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | Active ASP.NET Core environment | `Development` |
| `ConnectionStrings__PostgreSQL` | PostgreSQL database connection string | `Host=localhost;Port=5432;Database=enterprise_hospital_db;Username=hospital_admin;Password=SecurePassword123!` |
| `Redis__Enabled` | Enable Redis cache integration | `true` |
| `Redis__Configuration` | Redis server address | `localhost:6379` |
| `Hangfire__Enabled` | Enable Hangfire background processing | `true` |
| `Hangfire__DashboardPath` | Hangfire dashboard endpoint URL | `/hangfire` |
| `Authentication__Jwt__Issuer` | JWT issuer claims validation | `EnterpriseHospitalAPI` |
| `Authentication__Jwt__Audience` | JWT audience claims validation | `EnterpriseHospitalClients` |
| `Authentication__Jwt__SigningKey` | HMAC-SHA256 secret key | Minimum 32 characters required |
