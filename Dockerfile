# Multi-Stage Dockerfile for Enterprise Hospital Management System (ASP.NET Core 8 API Host)

# --- Stage 1: Build & Restore Stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy Solution, Directory Build Props & .editorconfig for Central Package Management & StyleCop
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]
COPY [".editorconfig", "./"]

# Copy Project Files (.csproj)
COPY ["src/Backend/Hospital.Api/Hospital.Api.csproj", "src/Backend/Hospital.Api/"]
COPY ["src/Backend/Hospital.Application/Hospital.Application.csproj", "src/Backend/Hospital.Application/"]
COPY ["src/Backend/Hospital.Domain/Hospital.Domain.csproj", "src/Backend/Hospital.Domain/"]
COPY ["src/Backend/Hospital.Infrastructure/Hospital.Infrastructure.csproj", "src/Backend/Hospital.Infrastructure/"]
COPY ["src/Backend/Hospital.Jobs/Hospital.Jobs.csproj", "src/Backend/Hospital.Jobs/"]
COPY ["src/Shared/Hospital.SharedKernel/Hospital.SharedKernel.csproj", "src/Shared/Hospital.SharedKernel/"]
COPY ["src/Shared/Hospital.Contracts/Hospital.Contracts.csproj", "src/Shared/Hospital.Contracts/"]
COPY ["src/Shared/Hospital.Observability/Hospital.Observability.csproj", "src/Shared/Hospital.Observability/"]

# Restore Nuget Packages
RUN dotnet restore "src/Backend/Hospital.Api/Hospital.Api.csproj"

# Copy Complete Source Code & Build
COPY ["src/", "src/"]
WORKDIR "/src/src/Backend/Hospital.Api"
RUN dotnet build "Hospital.Api.csproj" -c Release -o /app/build

# --- Stage 2: Publish Stage ---
FROM build AS publish
RUN dotnet publish "Hospital.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# --- Stage 3: Production Runtime Stage ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for container health checks
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

# Environment Defaults
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
EXPOSE 5001

# Health Check Command
HEALTHCHECK --interval=15s --timeout=5s --start-period=20s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

ENTRYPOINT ["dotnet", "Hospital.Api.dll"]
