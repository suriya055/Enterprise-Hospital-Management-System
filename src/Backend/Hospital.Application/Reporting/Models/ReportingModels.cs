using Hospital.Domain.Reporting.Common;

namespace Hospital.Application.Reporting.Models;

public sealed record ExecutiveDashboardDto(
    string PeriodName,
    int TotalEncounters,
    double AppointmentOccupancyRate,
    decimal TotalBilledAmount,
    decimal TotalCollectedAmount,
    decimal OutstandingArAmount,
    double InventoryTurnoverRate,
    int LowStockItemCount,
    DateTimeOffset GeneratedAt);

public sealed record ClinicalKpiDto(
    Guid Id,
    TimePeriod Period,
    string PeriodName,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    int TotalEncounters,
    double AverageConsultationMinutes,
    string TopDiagnosesJson);

public sealed record OperationalKpiDto(
    Guid Id,
    TimePeriod Period,
    string PeriodName,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    double AppointmentOccupancyRate,
    double AverageCheckInWaitMinutes,
    double AverageLabTurnaroundMinutes,
    double AveragePharmacyFulfillmentMinutes);

public sealed record FinancialKpiDto(
    Guid Id,
    TimePeriod Period,
    string PeriodName,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    decimal TotalBilledAmount,
    decimal TotalCollectedAmount,
    decimal OutstandingArAmount,
    double ClaimApprovalRate,
    double ClaimDenialRate);

public sealed record SupplyChainKpiDto(
    Guid Id,
    TimePeriod Period,
    string PeriodName,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    double InventoryTurnoverRate,
    int StockoutIncidentsCount,
    decimal ExpiryLossValue);

public sealed record ExportReportRequest(
    ReportType ReportType,
    TimePeriod Period,
    string ExportFormat = "JSON");
