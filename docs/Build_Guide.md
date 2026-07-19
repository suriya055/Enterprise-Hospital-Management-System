# Build Guide

## Restore

```powershell
dotnet restore EnterpriseHospital.sln
```

## Build

```powershell
dotnet build EnterpriseHospital.sln --configuration Release
```

## Test

```powershell
dotnet test EnterpriseHospital.sln --configuration Release
```

## Publish API

```powershell
dotnet publish src/Backend/Hospital.Api/Hospital.Api.csproj --configuration Release --output artifacts/api
```

## Publish Desktop

```powershell
dotnet publish src/Desktop/Hospital.Desktop.App/Hospital.Desktop.App.csproj --configuration Release --output artifacts/desktop
```

MSIX packaging is reserved for the packaging phase and should be automated before production distribution.
