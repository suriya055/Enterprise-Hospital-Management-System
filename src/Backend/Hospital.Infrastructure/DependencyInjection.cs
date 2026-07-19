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
        var redisOptions = configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>()
            ?? new RedisOptions();
        var hangfireOptions = configuration.GetSection(HangfireOptions.SectionName).Get<HangfireOptions>()
            ?? new HangfireOptions();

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
                databaseOptions.ConnectionString,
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
                        options.UseNpgsqlConnection(databaseOptions.ConnectionString));
            });
            services.AddHangfireServer();
        }

        IHealthChecksBuilder healthChecks = services.AddHealthChecks()
            .AddDbContextCheck<HospitalDbContext>("postgresql", HealthStatus.Unhealthy);

        if (redisOptions.Enabled)
        {
            healthChecks.AddRedis(redisOptions.Configuration, "redis", HealthStatus.Unhealthy);
        }

        return services;
    }

    /// <summary>
    /// Applies any pending EF Core migrations and seeds initial master data, employees, patients, doctors, appointments, EMR encounters, lab orders, pharmacy orders, billing invoices, inventory items, reporting projections, and notification templates.
    /// </summary>
    public static async Task ApplyMigrationsAsync(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        HospitalDbContext context = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        await context.Database.MigrateAsync().ConfigureAwait(false);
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
    }
}
