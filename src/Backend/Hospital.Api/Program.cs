using System.Text;
using Asp.Versioning;
using Hangfire;
using Hospital.Api.Appointment;
using Hospital.Api.Authentication;
using Hospital.Api.Authorization;
using Hospital.Api.Billing;
using Hospital.Api.Doctor;
using Hospital.Api.EMR;
using Hospital.Api.Employee;
using Hospital.Api.Inventory;
using Hospital.Api.Laboratory;
using Hospital.Api.MasterData;
using Hospital.Api.Middleware;
using Hospital.Api.Notification;
using Hospital.Api.Patient;
using Hospital.Api.Pharmacy;
using Hospital.Api.Reporting;
using Hospital.Application;
using Hospital.Application.Authentication.Models;
using Hospital.Infrastructure;
using Hospital.Infrastructure.Configuration;
using Hospital.Jobs;
using Hospital.Observability.Logging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Serilog;

Log.Logger = SerilogBootstrapper.CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithProcessId()
            .Enrich.WithThreadId()
            .WriteTo.Console()
            .WriteTo.File("logs/api-.log", rollingInterval: RollingInterval.Day);
    });

    builder.Services.AddApplication(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddJobFoundation();

    builder.Services.AddProblemDetails();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    AuthenticationOptions authenticationOptions = builder.Configuration.GetSection(AuthenticationOptions.SectionName).Get<AuthenticationOptions>()
        ?? new AuthenticationOptions();
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(jwt =>
        {
            jwt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = authenticationOptions.Jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = authenticationOptions.Jwt.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authenticationOptions.Jwt.SigningKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),
            };
        });
    builder.Services.AddAuthorization();
    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    });

    WebApplication app = builder.Build();

    // Ensure PostgreSQL connection, create schemas, apply EF Core migrations, and execute seeders
    await Hospital.Infrastructure.DependencyInjection.ApplyMigrationsAsync(app.Services);

    app.UseSerilogRequestLogging();
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<GlobalExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapGet("/", () => Results.Ok(new
    {
        Name = "Enterprise Hospital Management System API",
        Version = "0.17.0",
        Status = "Online & Operational",
        Documentation = "/swagger",
        Hangfire = "/hangfire",
        Health = "/health",
        VersionInfo = "/health/version"
    })).AllowAnonymous();

    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResultStatusCodes =
        {
            [HealthStatus.Healthy] = StatusCodes.Status200OK,
            [HealthStatus.Degraded] = StatusCodes.Status200OK,
            [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
        },
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var response = new
            {
                status = report.Status.ToString(),
                results = report.Entries.ToDictionary(
                    e => e.Key,
                    e => new
                    {
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description,
                        exception = e.Value.Exception?.Message,
                        duration = e.Value.Duration.ToString()
                    })
            };
            await context.Response.WriteAsJsonAsync(response);
        }
    });
    app.MapGet("/metrics", () => Results.Text(
        "# HELP hospital_api_up Whether the Hospital API process is available.\n" +
        "# TYPE hospital_api_up gauge\n" +
        "hospital_api_up 1\n",
        "text/plain; version=0.0.4"));
    app.MapAuthenticationEndpoints();
    app.MapAuthorizationEndpoints();
    app.MapMasterDataEndpoints();
    app.MapEmployeeEndpoints();
    app.MapPatientEndpoints();
    app.MapDoctorEndpoints();
    app.MapAppointmentEndpoints();
    app.MapEmrEndpoints();
    app.MapLaboratoryEndpoints();
    app.MapPharmacyEndpoints();
    app.MapBillingEndpoints();
    app.MapInventoryEndpoints();
    app.MapReportingEndpoints();
    app.MapNotificationEndpoints();
    app.MapGet("/health/version", () => Results.Ok(new
    {
        Name = "Enterprise Hospital Management System API",
        Version = "0.17.0",
        Status = "Authentication, RBAC, Master Data, Employee, Patient, Doctor, Appointment, EMR, Laboratory, Pharmacy, Billing, Inventory, Reporting & Notification Systems Ready",
    }))
    .WithName("Version");

    var hangfireOptions = app.Configuration.GetSection(HangfireOptions.SectionName).Get<HangfireOptions>()
        ?? new HangfireOptions();
    if (hangfireOptions.Enabled)
    {
        app.MapHangfireDashboard(hangfireOptions.DashboardPath);
    }

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "API host terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program
{
}
