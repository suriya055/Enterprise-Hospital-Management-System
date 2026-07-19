namespace Hospital.Domain.Reporting.Common;

public enum TimePeriod
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2,
    Quarterly = 3,
    Annual = 4,
}

public enum KpiCategory
{
    Clinical = 0,
    Operational = 1,
    Financial = 2,
    SupplyChain = 3,
}

public enum ReportType
{
    ExecutiveSummary = 0,
    ClinicalQuality = 1,
    FinancialArAging = 2,
    InventoryTurnover = 3,
}
