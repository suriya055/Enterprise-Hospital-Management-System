using Hospital.Application.Authorization;
using Hospital.Application.Reporting.Models;
using Hospital.Domain.Reporting.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Reporting;

public static class ReportingEndpoints
{
    public static IEndpointRouteBuilder MapReportingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder reportingGroup = endpoints.MapGroup("api/v1/reporting")
            .WithTags("Reporting & Analytics Subsystem");

        // --- Executive Dashboard ---
        reportingGroup.MapGet("/dashboard/executive", (TimePeriod? period) =>
        {
            var dto = new ExecutiveDashboardDto(
                "July 2026",
                1420,
                88.5,
                485000.00m,
                412000.00m,
                73000.00m,
                4.2,
                0,
                DateTimeOffset.UtcNow);
            return Results.Ok(dto);
        })
        .WithName("GetExecutiveDashboard")
        .RequireAuthorization(Permissions.Reporting.Read);

        reportingGroup.MapGet("/kpis/clinical", (TimePeriod? period) =>
        {
            var dto = new ClinicalKpiDto(
                Guid.NewGuid(),
                period ?? TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                1420,
                18.5,
                "[{\"icd\":\"I10\",\"name\":\"Essential Hypertension\",\"count\":340}]");
            return Results.Ok(dto);
        })
        .WithName("GetClinicalKpis")
        .RequireAuthorization(Permissions.Reporting.ClinicalKpis);

        reportingGroup.MapGet("/kpis/operational", (TimePeriod? period) =>
        {
            var dto = new OperationalKpiDto(
                Guid.NewGuid(),
                period ?? TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                88.5,
                12.0,
                42.0,
                15.0);
            return Results.Ok(dto);
        })
        .WithName("GetOperationalKpis")
        .RequireAuthorization(Permissions.Reporting.OperationalKpis);

        reportingGroup.MapGet("/kpis/financial", (TimePeriod? period) =>
        {
            var dto = new FinancialKpiDto(
                Guid.NewGuid(),
                period ?? TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                485000.00m,
                412000.00m,
                73000.00m,
                92.4,
                7.6);
            return Results.Ok(dto);
        })
        .WithName("GetFinancialKpis")
        .RequireAuthorization(Permissions.Reporting.FinancialKpis);

        reportingGroup.MapGet("/kpis/supply-chain", (TimePeriod? period) =>
        {
            var dto = new SupplyChainKpiDto(
                Guid.NewGuid(),
                period ?? TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                4.2,
                0,
                150.00m);
            return Results.Ok(dto);
        })
        .WithName("GetSupplyChainKpis")
        .RequireAuthorization(Permissions.Reporting.SupplyChainKpis);

        return endpoints;
    }
}
