using Hangfire;
using Hangfire.PostgreSql;
using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Employee.Abstractions;
using Hospital.Contracts.Time;
using Hospital.Infrastructure.Appointment.Seed;
using Hospital.Infrastructure.Authentication;
using Hospital.Infrastructure.Authorization;
using Hospital.Infrastructure.Authorization.Seed;
using Hospital.Infrastructure.Billing.Seed;
using Hospital.Infrastructure.Configuration;
using Hospital.Infrastructure.Doctor.Seed;
using Hospital.Infrastructure.EMR.Seed;
using Hospital.Infrastructure.Employee.Seed;
using Hospital.Infrastructure.Employee.Storage;
using Hospital.Infrastructure.Inventory.Seed;
using Hospital.Infrastructure.Laboratory.Seed;
using Hospital.Infrastructure.MasterData.Seed;
using Hospital.Infrastructure.Notification.Seed;
using Hospital.Infrastructure.Patient.Seed;
using Hospital.Infrastructure.Persistence;
using Hospital.Infrastructure.Pharmacy.Seed;
using Hospital.Infrastructure.Reporting.Seed;
using Hospital.Infrastructure.Time;
using Hospital.Observability.Correlation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Hospital.Infrastructure;

/// <summary>
/// Registers infrastructure services: persistence, cache, background jobs, authorization engine, master data, employee, patient, doctor, appointment, EMR, laboratory, pharmacy, billing, inventory, reporting, and notification seeders.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<HangfireOptions>(configuration.GetSection(HangfireOptions.SectionName));

        var databaseOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>()
            ?? new DatabaseOptions();

        string? connectionString = configuration.GetConnectionString("PostgreSQL");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = configuration["Database:ConnectionString"];
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = databaseOptions.ConnectionString;
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "PostgreSQL connection string is missing or uninitialized. " +
                "Ensure 'ConnectionStrings:PostgreSQL' or 'Database:ConnectionString' is configured in appsettings.json or environment variables.");
        }

        var redisOptions = configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>()
            ?? new RedisOptions();
        var hangfireOptions = configuration.GetSection(HangfireOptions.SectionName).Get<HangfireOptions>()
            ?? new HangfireOptions();

        services.AddMemoryCache();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        // Authentication Infrastructure (Phase 03)
        services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ISecureTokenGenerator, SecureTokenGenerator>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Authorization Infrastructure (Phase 04)
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        // Master Data Infrastructure (Phase 05)
        services.AddScoped<MasterDataSeeder>();

        // Employee Infrastructure (Phase 06)
        services.AddSingleton<IFileStorageProvider, LocalFileStorageProvider>();
        services.AddScoped<EmployeeSeeder>();

        // Patient Infrastructure (Phase 07)
        services.AddScoped<Hospital.Application.Patient.Abstractions.IPatientRepository, Patient.PatientRepository>();
        services.AddScoped<Hospital.Application.Patient.Abstractions.IMrnGenerator, Patient.DefaultMrnGenerator>();
        services.AddScoped<Hospital.Application.Patient.Services.IPatientCoreService, Hospital.Application.Patient.Services.PatientCoreService>();
        services.AddScoped<PatientSeeder>();

        // Doctor Infrastructure (Phase 08)
        services.AddScoped<DoctorSeeder>();

        // Appointment Infrastructure (Phase 09)
        services.AddScoped<AppointmentSeeder>();

        // EMR Infrastructure (Phase 10)
        services.AddScoped<EMRSeeder>();

        // Laboratory Infrastructure (Phase 11)
        services.AddScoped<LaboratorySeeder>();

        // Pharmacy Infrastructure (Phase 12)
        services.AddScoped<PharmacySeeder>();

        // Billing Infrastructure (Phase 13)
        services.AddScoped<BillingSeeder>();

        // Inventory Infrastructure (Phase 14)
        services.AddScoped<InventorySeeder>();

        // Reporting Infrastructure (Phase 15)
        services.AddScoped<ReportingSeeder>();

        // Notification Infrastructure (Phase 16)
        services.AddScoped<NotificationSeeder>();

        services.AddDbContext<HospitalDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "auth"));
        });

        if (redisOptions.Enabled)
        {
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(redisOptions.Configuration));
        }

        if (hangfireOptions.Enabled)
        {
            services.AddHangfire(config =>
            {
                config.UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(options =>
                        options.UseNpgsqlConnection(connectionString));
            });
            services.AddHangfireServer();
        }

        IHealthChecksBuilder healthChecks = services.AddHealthChecks()
            .AddDbContextCheck<HospitalDbContext>("postgresql", failureStatus: HealthStatus.Degraded);

        if (redisOptions.Enabled && !string.IsNullOrWhiteSpace(redisOptions.Configuration))
        {
            healthChecks.AddRedis(redisOptions.Configuration, "redis", failureStatus: HealthStatus.Degraded);
        }

        return services;
    }

    /// <summary>
    /// Applies EF Core migrations and seeds initial data after ensuring database connectivity and schema presence.
    /// </summary>
    public static async Task ApplyMigrationsAsync(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        HospitalDbContext context = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        ILoggerFactory loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
        ILogger logger = loggerFactory.CreateLogger("DatabaseInitializer");

        int retries = 10;
        int delaySeconds = 3;
        bool connected = false;

        for (int i = 1; i <= retries; i++)
        {
            try
            {
                logger.LogInformation("Attempting PostgreSQL database connection (Attempt {Attempt}/{Retries})...", i, retries);
                if (await context.Database.CanConnectAsync().ConfigureAwait(false))
                {
                    connected = true;
                    logger.LogInformation("Successfully connected to PostgreSQL database.");
                    break;
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning("PostgreSQL connection attempt {Attempt} failed: {Message}", i, ex.Message);
            }

            await Task.Delay(TimeSpan.FromSeconds(delaySeconds)).ConfigureAwait(false);
        }

        if (!connected)
        {
            logger.LogWarning("Could not establish initial connection check; proceeding to execute Database.MigrateAsync()...");
        }

        // Ensure all application schemas exist prior to executing migrations
        string createSchemasSql = @"
            CREATE SCHEMA IF NOT EXISTS auth;
            CREATE SCHEMA IF NOT EXISTS master;
            CREATE SCHEMA IF NOT EXISTS employee;
            CREATE SCHEMA IF NOT EXISTS patient;
            CREATE SCHEMA IF NOT EXISTS doctor;
            CREATE SCHEMA IF NOT EXISTS appointment;
            CREATE SCHEMA IF NOT EXISTS emr;
            CREATE SCHEMA IF NOT EXISTS laboratory;
            CREATE SCHEMA IF NOT EXISTS pharmacy;
            CREATE SCHEMA IF NOT EXISTS billing;
            CREATE SCHEMA IF NOT EXISTS inventory;
            CREATE SCHEMA IF NOT EXISTS reporting;
            CREATE SCHEMA IF NOT EXISTS notification;

            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'inventory' AND table_name = 'inventory_timeline_events') THEN
                    ALTER TABLE inventory.inventory_timeline_events DROP CONSTRAINT IF EXISTS ""FK_inventory_timeline_events_inventory_items_AggregateId"";
                    ALTER TABLE inventory.inventory_timeline_events DROP CONSTRAINT IF EXISTS ""FK_inventory_timeline_events_purchase_orders_AggregateId"";
                    ALTER TABLE inventory.inventory_timeline_events ADD COLUMN IF NOT EXISTS ""InventoryItemId"" uuid NULL;
                    ALTER TABLE inventory.inventory_timeline_events ADD COLUMN IF NOT EXISTS ""PurchaseOrderId"" uuid NULL;
                END IF;
            END $$;

            CREATE TABLE IF NOT EXISTS patient.emergency_contacts (
                ""Id"" uuid NOT NULL PRIMARY KEY,
                ""PatientId"" uuid NOT NULL,
                ""Name"" character varying(128) NOT NULL,
                ""Relationship"" character varying(64) NOT NULL,
                ""Phone"" character varying(64) NOT NULL,
                ""Address"" text NULL,
                ""Priority"" integer NOT NULL,
                ""IsNextOfKin"" boolean NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS patient.patient_insurances (
                ""Id"" uuid NOT NULL PRIMARY KEY,
                ""PatientId"" uuid NOT NULL,
                ""ProviderName"" character varying(128) NOT NULL,
                ""PolicyNumber"" character varying(128) NOT NULL,
                ""GroupNumber"" text NULL,
                ""CoveragePercentage"" numeric NOT NULL,
                ""StartDate"" timestamp with time zone NOT NULL,
                ""EndDate"" timestamp with time zone NULL,
                ""IsPrimary"" boolean NOT NULL,
                ""Status"" text NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS patient.patient_clinical_profiles (
                ""Id"" uuid NOT NULL PRIMARY KEY,
                ""PatientId"" uuid NOT NULL UNIQUE,
                ""BloodGroup"" character varying(16) NOT NULL,
                ""Allergies"" text NOT NULL,
                ""MedicalAlerts"" text NOT NULL,
                ""ChronicConditions"" text NOT NULL,
                ""HighRiskFlags"" text NOT NULL,
                ""LastUpdatedBy"" text NOT NULL,
                ""UpdatedAt"" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS patient.patient_consents (
                ""Id"" uuid NOT NULL PRIMARY KEY,
                ""PatientId"" uuid NOT NULL,
                ""ConsentType"" character varying(64) NOT NULL,
                ""IsGranted"" boolean NOT NULL,
                ""Notes"" text NULL,
                ""UpdatedAt"" timestamp with time zone NOT NULL
            );

            CREATE TABLE IF NOT EXISTS patient.patient_consent_versions (
                ""Id"" uuid NOT NULL PRIMARY KEY,
                ""ConsentId"" uuid NOT NULL,
                ""VersionNumber"" integer NOT NULL,
                ""IsGranted"" boolean NOT NULL,
                ""UpdatedBy"" text NOT NULL,
                ""Notes"" text NULL,
                ""EffectiveFrom"" timestamp with time zone NOT NULL,
                ""ExpirationDate"" timestamp with time zone NULL,
                ""RevokedBy"" text NULL,
                ""RevokedAt"" timestamp with time zone NULL
            );

            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""ConsentId"" uuid NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""VersionNumber"" integer NOT NULL DEFAULT 1;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""IsGranted"" boolean NOT NULL DEFAULT true;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""UpdatedBy"" text NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""Notes"" text NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""EffectiveFrom"" timestamp with time zone NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""ExpirationDate"" timestamp with time zone NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""RevokedBy"" text NULL;
            ALTER TABLE patient.patient_consent_versions ADD COLUMN IF NOT EXISTS ""RevokedAt"" timestamp with time zone NULL;

            ALTER TABLE patient.patients ADD COLUMN IF NOT EXISTS ""NationalId"" character varying(64) NULL;
            ALTER TABLE patient.patients ADD COLUMN IF NOT EXISTS ""StreetAddress"" text NULL;
            ALTER TABLE patient.patients ADD COLUMN IF NOT EXISTS ""City"" text NULL;
            ALTER TABLE patient.patients ADD COLUMN IF NOT EXISTS ""PostalCode"" text NULL;
            ALTER TABLE patient.patients ADD COLUMN IF NOT EXISTS ""OriginalFacilityId"" uuid NULL;

            ALTER TABLE patient.patient_timeline_events ADD COLUMN IF NOT EXISTS ""Category"" integer NOT NULL DEFAULT 1;
            ALTER TABLE patient.patient_timeline_events ADD COLUMN IF NOT EXISTS ""CorrelationId"" text NULL;
            ALTER TABLE patient.patient_timeline_events ADD COLUMN IF NOT EXISTS ""Workstation"" text NULL;
            ALTER TABLE patient.patient_timeline_events ADD COLUMN IF NOT EXISTS ""Module"" text NULL;
        ";
        await context.Database.ExecuteSqlRawAsync(createSchemasSql).ConfigureAwait(false);

        // Apply EF Core Migrations
        logger.LogInformation("Applying EF Core migrations...");
        await context.Database.MigrateAsync().ConfigureAwait(false);
        logger.LogInformation("EF Core migrations applied successfully.");

        // Execute Domain Seeders
        logger.LogInformation("Executing database seeders...");
        await RbacSeeder.SeedAsync(context).ConfigureAwait(false);

        MasterDataSeeder masterDataSeeder = scope.ServiceProvider.GetRequiredService<MasterDataSeeder>();
        await masterDataSeeder.SeedAsync().ConfigureAwait(false);

        EmployeeSeeder employeeSeeder = scope.ServiceProvider.GetRequiredService<EmployeeSeeder>();
        await employeeSeeder.SeedAsync().ConfigureAwait(false);

        PatientSeeder patientSeeder = scope.ServiceProvider.GetRequiredService<PatientSeeder>();
        await patientSeeder.SeedAsync().ConfigureAwait(false);

        DoctorSeeder doctorSeeder = scope.ServiceProvider.GetRequiredService<DoctorSeeder>();
        await doctorSeeder.SeedAsync().ConfigureAwait(false);

        AppointmentSeeder appointmentSeeder = scope.ServiceProvider.GetRequiredService<AppointmentSeeder>();
        await appointmentSeeder.SeedAsync().ConfigureAwait(false);

        EMRSeeder emrSeeder = scope.ServiceProvider.GetRequiredService<EMRSeeder>();
        await emrSeeder.SeedAsync().ConfigureAwait(false);

        LaboratorySeeder laboratorySeeder = scope.ServiceProvider.GetRequiredService<LaboratorySeeder>();
        await laboratorySeeder.SeedAsync().ConfigureAwait(false);

        PharmacySeeder pharmacySeeder = scope.ServiceProvider.GetRequiredService<PharmacySeeder>();
        await pharmacySeeder.SeedAsync().ConfigureAwait(false);

        BillingSeeder billingSeeder = scope.ServiceProvider.GetRequiredService<BillingSeeder>();
        await billingSeeder.SeedAsync().ConfigureAwait(false);

        InventorySeeder inventorySeeder = scope.ServiceProvider.GetRequiredService<InventorySeeder>();
        await inventorySeeder.SeedAsync().ConfigureAwait(false);

        ReportingSeeder reportingSeeder = scope.ServiceProvider.GetRequiredService<ReportingSeeder>();
        await reportingSeeder.SeedAsync().ConfigureAwait(false);

        NotificationSeeder notificationSeeder = scope.ServiceProvider.GetRequiredService<NotificationSeeder>();
        await notificationSeeder.SeedAsync().ConfigureAwait(false);

        logger.LogInformation("All database seeders completed successfully.");
    }
}
