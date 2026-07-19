# Environment Configuration Guide

## Environments

- Development: local workstation and Docker infrastructure.
- Testing: automated test and integration environment.
- Production: self-hosted hospital server or cloud-hosted deployment.

## Backend Configuration

Backend configuration is stored in `appsettings.json` and environment-specific overrides:

- `Database`
- `Redis`
- `Hangfire`
- `Serilog`

Production connection strings and secrets must be supplied through secure deployment configuration, not source control.

## Desktop Configuration

Desktop configuration is stored in:

- `src/Desktop/Hospital.Desktop.App/appsettings.json`
- `src/Desktop/Hospital.Desktop.App/appsettings.Development.json`

The desktop foundation supports self-hosted and cloud deployment models through configuration.

## Logging

Logs are written to rolling files under `logs/` for local development. Production log storage should be configured per deployment model.
