using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Reporting.Seed;

public sealed class ReportingSeeder(HospitalDbContext dbContext, ILogger<ReportingSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.ClinicalKpiSummaries.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Executive KPI Reporting Projections…");

                await dbContext.ClinicalKpiSummaries.AddRangeAsync(SeedReportingProvider.GetSeedClinicalKpis(), cancellationToken);
                await dbContext.OperationalKpiSummaries.AddRangeAsync(SeedReportingProvider.GetSeedOperationalKpis(), cancellationToken);
                await dbContext.FinancialKpiSummaries.AddRangeAsync(SeedReportingProvider.GetSeedFinancialKpis(), cancellationToken);
                await dbContext.SupplyChainKpiSummaries.AddRangeAsync(SeedReportingProvider.GetSeedSupplyChainKpis(), cancellationToken);

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Reporting Projections Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Reporting Projections.");
            throw;
        }
    }
}
