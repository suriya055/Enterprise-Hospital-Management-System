FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Backend/Hospital.Api/Hospital.Api.csproj", "src/Backend/Hospital.Api/"]
COPY ["src/Backend/Hospital.Application/Hospital.Application.csproj", "src/Backend/Hospital.Application/"]
COPY ["src/Backend/Hospital.Domain/Hospital.Domain.csproj", "src/Backend/Hospital.Domain/"]
COPY ["src/Backend/Hospital.Infrastructure/Hospital.Infrastructure.csproj", "src/Backend/Hospital.Infrastructure/"]
COPY ["src/Backend/Hospital.Jobs/Hospital.Jobs.csproj", "src/Backend/Hospital.Jobs/"]
COPY ["src/Shared/Hospital.SharedKernel/Hospital.SharedKernel.csproj", "src/Shared/Hospital.SharedKernel/"]
COPY ["src/Shared/Hospital.Contracts/Hospital.Contracts.csproj", "src/Shared/Hospital.Contracts/"]
COPY ["src/Shared/Hospital.Observability/Hospital.Observability.csproj", "src/Shared/Hospital.Observability/"]

RUN dotnet restore "src/Backend/Hospital.Api/Hospital.Api.csproj"

COPY . .
WORKDIR "/src/src/Backend/Hospital.Api"
RUN dotnet build "Hospital.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Hospital.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Hospital.Api.dll"]
