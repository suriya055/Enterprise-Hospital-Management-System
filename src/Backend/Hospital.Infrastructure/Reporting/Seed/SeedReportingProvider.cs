using Hospital.Domain.Reporting;
using Hospital.Domain.Reporting.Common;

namespace Hospital.Infrastructure.Reporting.Seed;

public static class SeedReportingProvider
{
    public static List<ClinicalKpiSummary> GetSeedClinicalKpis()
    {
        return [
            new ClinicalKpiSummary(
                TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                totalEncounters: 1420,
                averageConsultationMinutes: 18.5,
                topDiagnosesJson: "[{\"icd\":\"I10\",\"name\":\"Essential Hypertension\",\"count\":340},{\"icd\":\"E11\",\"name\":\"Type 2 Diabetes\",\"count\":215}]")
        ];
    }

    public static List<OperationalKpiSummary> GetSeedOperationalKpis()
    {
        return [
            new OperationalKpiSummary(
                TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                appointmentOccupancyRate: 88.5,
                averageCheckInWaitMinutes: 12.0,
                averageLabTurnaroundMinutes: 42.0,
                averagePharmacyFulfillmentMinutes: 15.0)
        ];
    }

    public static List<FinancialKpiSummary> GetSeedFinancialKpis()
    {
        return [
            new FinancialKpiSummary(
                TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                totalBilledAmount: 485000.00m,
                totalCollectedAmount: 412000.00m,
                outstandingArAmount: 73000.00m,
                claimApprovalRate: 92.4,
                claimDenialRate: 7.6)
        ];
    }

    public static List<SupplyChainKpiSummary> GetSeedSupplyChainKpis()
    {
        return [
            new SupplyChainKpiSummary(
                TimePeriod.Monthly,
                "July 2026",
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
                inventoryTurnoverRate: 4.2,
                stockoutIncidentsCount: 0,
                expiryLossValue: 150.00m)
        ];
    }
}
