# Dependency Manifest & System Matrix

## Core Runtime & Framework Versions

- **.NET SDK**: `8.0.422 (net8.0 / net8.0-windows)`
- **PostgreSQL**: `16-alpine`
- **Redis**: `7.2-alpine`
- **Prometheus**: `v2.50.0`
- **Grafana**: `10.3.0`

---

## Key NuGet Packages & Versions (`Directory.Packages.props`)

| Package Name | Version | Bounded Context / Purpose |
| :--- | :--- | :--- |
| `Microsoft.EntityFrameworkCore` | `8.0.22` | ORM Data Persistence |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `8.0.11` | PostgreSQL Database Provider |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `8.0.22` | JWT Authentication |
| `BCrypt.Net-Next` | `4.0.3` | Password Hashing |
| `Hangfire.AspNetCore` | `1.8.17` | Background Job Engine |
| `Hangfire.PostgreSql` | `1.20.10` | Hangfire Postgres Persistence |
| `CommunityToolkit.Mvvm` | `8.4.0` | WPF Desktop MVVM Pattern |
| `Serilog.AspNetCore` | `8.0.3` | Structured Logging |
| `StackExchange.Redis` | `2.8.16` | Distributed Caching |
| `StyleCop.Analyzers` | `1.2.0-beta.556` | Static Code Analysis |
| `xunit` | `2.9.3` | Unit Test Framework |
