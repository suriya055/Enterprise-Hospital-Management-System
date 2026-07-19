using Hospital.Domain.Reporting;
using Hospital.Domain.Reporting.Common;
using Xunit;

namespace Hospital.UnitTests.Reporting;

public class ReportingProjectionsTests
{
    [Fact]
    public void ClinicalKpiSummary_InitializesCorrectly()
    {
        // Arrange & Act
        var summary = new ClinicalKpiSummary(
            TimePeriod.Monthly,
            "July 2026",
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
            totalEncounters: 1500,
            averageConsultationMinutes: 20.5,
            topDiagnosesJson: "[{\"icd\":\"I10\",\"name\":\"Hypertension\",\"count\":400}]");

        // Assert
        Assert.Equal(TimePeriod.Monthly, summary.Period);
        Assert.Equal("July 2026", summary.PeriodName);
        Assert.Equal(1500, summary.TotalEncounters);
        Assert.Equal(20.5, summary.AverageConsultationMinutes);
        Assert.Contains("Hypertension", summary.TopDiagnosesJson);
    }

    [Fact]
    public void OperationalKpiSummary_InitializesCorrectly()
    {
        // Arrange & Act
        var summary = new OperationalKpiSummary(
            TimePeriod.Monthly,
            "July 2026",
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
            appointmentOccupancyRate: 90.0,
            averageCheckInWaitMinutes: 10.0,
            averageLabTurnaroundMinutes: 30.0,
            averagePharmacyFulfillmentMinutes: 12.0);

        // Assert
        Assert.Equal(90.0, summary.AppointmentOccupancyRate);
        Assert.Equal(10.0, summary.AverageCheckInWaitMinutes);
        Assert.Equal(30.0, summary.AverageLabTurnaroundMinutes);
        Assert.Equal(12.0, summary.AveragePharmacyFulfillmentMinutes);
    }

    [Fact]
    public void FinancialKpiSummary_InitializesCorrectly()
    {
        // Arrange & Act
        var summary = new FinancialKpiSummary(
            TimePeriod.Monthly,
            "July 2026",
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
            totalBilledAmount: 500000.00m,
            totalCollectedAmount: 450000.00m,
            outstandingArAmount: 50000.00m,
            claimApprovalRate: 95.0,
            claimDenialRate: 5.0);

        // Assert
        Assert.Equal(500000.00m, summary.TotalBilledAmount);
        Assert.Equal(450000.00m, summary.TotalCollectedAmount);
        Assert.Equal(50000.00m, summary.OutstandingArAmount);
        Assert.Equal(95.0, summary.ClaimApprovalRate);
    }

    [Fact]
    public void SupplyChainKpiSummary_InitializesCorrectly()
    {
        // Arrange & Act
        var summary = new SupplyChainKpiSummary(
            TimePeriod.Monthly,
            "July 2026",
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero),
            inventoryTurnoverRate: 5.0,
            stockoutIncidentsCount: 0,
            expiryLossValue: 50.0m);

        // Assert
        Assert.Equal(5.0, summary.InventoryTurnoverRate);
        Assert.Equal(0, summary.StockoutIncidentsCount);
        Assert.Equal(50.0m, summary.ExpiryLossValue);
    }
}
