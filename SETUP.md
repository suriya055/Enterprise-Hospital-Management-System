# Enterprise Hospital Management System — Developer Setup Guide

## Local Development Workstation Setup

### Visual Studio 2022
1. Open `EnterpriseHospital.sln` in Visual Studio 2022 (v17.8+).
2. Set multiple startup projects:
   - `Hospital.Api` (Start)
   - `Hospital.Desktop.App` (Start)
3. Press `F5` to build and launch both API and WPF Desktop application simultaneously.

### VS Code
1. Open repository folder in VS Code.
2. Install recommended extensions when prompted (`.vscode/extensions.json`).
3. Press `F5` or select **Launch ASP.NET Core API** from the Debug menu.

---

## Workspace Project Architecture

```text
EnterpriseHospital.sln
 ├── src/
 │    ├── Backend/
 │    │    ├── Hospital.Api
 │    │    ├── Hospital.Application
 │    │    ├── Hospital.Domain
 │    │    ├── Hospital.Infrastructure
 │    │    └── Hospital.Jobs
 │    ├── Desktop/
 │    │    ├── Hospital.Desktop.App
 │    │    ├── Hospital.Desktop.Infrastructure
 │    │    ├── Hospital.Desktop.Shared
 │    │    └── Hospital.Desktop.Shell
 │    └── Shared/
 │         ├── Hospital.Contracts
 │         ├── Hospital.Observability
 │         └── Hospital.SharedKernel
 └── tests/
      ├── Unit/Hospital.UnitTests
      └── Integration/Hospital.IntegrationTests
```
