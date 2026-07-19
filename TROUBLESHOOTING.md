# Enterprise Hospital Management System — Troubleshooting Guide

## Common Issues & Resolutions

### 1. PostgreSQL Connection Failure
**Symptom**: `Npgsql.NpgsqlException: Connection refused`
**Resolution**:
1. Verify PostgreSQL service is running: `docker-compose ps hospital-postgres`
2. Ensure connection string in `.env` matches credentials:
   `Host=localhost;Port=5432;Database=enterprise_hospital_db;Username=hospital_admin;Password=SecurePassword123!`

### 2. Redis Connection Exception
**Symptom**: `StackExchange.Redis.RedisConnectionException`
**Resolution**:
1. Check Redis container status: `docker-compose ps hospital-redis`
2. If Redis is disabled, set `RedisOptions:Enabled=false` in `appsettings.Development.json`.

### 3. StyleCop SA1413 / Warning Error
**Symptom**: `error SA1413: Use trailing comma in multi-line initializers`
**Resolution**:
All multi-line initializers require a trailing comma under StyleCop rules (`TreatWarningsAsErrors=true`). Ensure every multi-line array/object initializer ends with a comma.

### 4. JWT Authorization 401 Unauthorized
**Symptom**: `401 Unauthorized` on API endpoints
**Resolution**:
Ensure request contains valid HTTP Header: `Authorization: Bearer <token>`. Obtain token from `/api/v1/auth/login`.
