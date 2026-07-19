using Hospital.Domain.MasterData.Common;
using Hospital.Domain.Reporting.Common;

namespace Hospital.Domain.Reporting;

public sealed class ClinicalKpiSummary : MasterEntity
{
    private ClinicalKpiSummary()
    {
        PeriodName = string.Empty;
        TopDiagnosesJson = "[]";
    }

    public ClinicalKpiSummary(
        TimePeriod period,
        string periodName,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        int totalEncounters,
        double averageConsultationMinutes,
        string topDiagnosesJson = "[]",
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"CLIN-KPI-{periodName}", $"Clinical KPI Summary ({periodName})", "Clinical Analytics Read Projection", 0, tenantId)
    {
        Period = period;
        PeriodName = periodName;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        TotalEncounters = totalEncounters;
        AverageConsultationMinutes = averageConsultationMinutes;
        TopDiagnosesJson = topDiagnosesJson;
    }

    public TimePeriod Period { get; private set; }

    public string PeriodName { get; private set; }

    public DateTimeOffset PeriodStart { get; private set; }

    public DateTimeOffset PeriodEnd { get; private set; }

    public int TotalEncounters { get; private set; }

    public double AverageConsultationMinutes { get; private set; }

    public string TopDiagnosesJson { get; private set; }
}

public sealed class OperationalKpiSummary : MasterEntity
{
    private OperationalKpiSummary()
    {
        PeriodName = string.Empty;
    }

    public OperationalKpiSummary(
        TimePeriod period,
        string periodName,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        double appointmentOccupancyRate,
        double averageCheckInWaitMinutes,
        double averageLabTurnaroundMinutes,
        double averagePharmacyFulfillmentMinutes,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"OPS-KPI-{periodName}", $"Operational KPI Summary ({periodName})", "Operational Analytics Read Projection", 0, tenantId)
    {
        Period = period;
        PeriodName = periodName;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        AppointmentOccupancyRate = appointmentOccupancyRate;
        AverageCheckInWaitMinutes = averageCheckInWaitMinutes;
        AverageLabTurnaroundMinutes = averageLabTurnaroundMinutes;
        AveragePharmacyFulfillmentMinutes = averagePharmacyFulfillmentMinutes;
    }

    public TimePeriod Period { get; private set; }

    public string PeriodName { get; private set; }

    public DateTimeOffset PeriodStart { get; private set; }

    public DateTimeOffset PeriodEnd { get; private set; }

    public double AppointmentOccupancyRate { get; private set; }

    public double AverageCheckInWaitMinutes { get; private set; }

    public double AverageLabTurnaroundMinutes { get; private set; }

    public double AveragePharmacyFulfillmentMinutes { get; private set; }
}

public sealed class FinancialKpiSummary : MasterEntity
{
    private FinancialKpiSummary()
    {
        PeriodName = string.Empty;
    }

    public FinancialKpiSummary(
        TimePeriod period,
        string periodName,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        decimal totalBilledAmount,
        decimal totalCollectedAmount,
        decimal outstandingArAmount,
        double claimApprovalRate,
        double claimDenialRate,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"FIN-KPI-{periodName}", $"Financial KPI Summary ({periodName})", "Financial Analytics Read Projection", 0, tenantId)
    {
        Period = period;
        PeriodName = periodName;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        TotalBilledAmount = totalBilledAmount;
        TotalCollectedAmount = totalCollectedAmount;
        OutstandingArAmount = outstandingArAmount;
        ClaimApprovalRate = claimApprovalRate;
        ClaimDenialRate = claimDenialRate;
    }

    public TimePeriod Period { get; private set; }

    public string PeriodName { get; private set; }

    public DateTimeOffset PeriodStart { get; private set; }

    public DateTimeOffset PeriodEnd { get; private set; }

    public decimal TotalBilledAmount { get; private set; }

    public decimal TotalCollectedAmount { get; private set; }

    public decimal OutstandingArAmount { get; private set; }

    public double ClaimApprovalRate { get; private set; }

    public double ClaimDenialRate { get; private set; }
}

public sealed class SupplyChainKpiSummary : MasterEntity
{
    private SupplyChainKpiSummary()
    {
        PeriodName = string.Empty;
    }

    public SupplyChainKpiSummary(
        TimePeriod period,
        string periodName,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        double inventoryTurnoverRate,
        int stockoutIncidentsCount,
        decimal expiryLossValue,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"SC-KPI-{periodName}", $"Supply Chain KPI Summary ({periodName})", "Supply Chain Analytics Read Projection", 0, tenantId)
    {
        Period = period;
        PeriodName = periodName;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        InventoryTurnoverRate = inventoryTurnoverRate;
        StockoutIncidentsCount = stockoutIncidentsCount;
        ExpiryLossValue = expiryLossValue;
    }

    public TimePeriod Period { get; private set; }

    public string PeriodName { get; private set; }

    public DateTimeOffset PeriodStart { get; private set; }

    public DateTimeOffset PeriodEnd { get; private set; }

    public double InventoryTurnoverRate { get; private set; }

    public int StockoutIncidentsCount { get; private set; }

    public decimal ExpiryLossValue { get; private set; }
}

public sealed class ReportingTimelineEvent
{
    private ReportingTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public ReportingTimelineEvent(Guid aggregateId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        AggregateId = aggregateId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AggregateId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditReportingChange
{
    private AuditReportingChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditReportingChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "ReportingProjection";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class ReportingOutboxMessage
{
    private ReportingOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public ReportingOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "REPORTING_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
