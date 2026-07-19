using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.MasterData.Seed;

public sealed class MasterDataSeeder(HospitalDbContext dbContext, ILogger<MasterDataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.HospitalProfiles.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding default Hospital Profile…");
                await dbContext.HospitalProfiles.AddAsync(SeedOrgStructureProvider.GetDefaultHospitalProfile(), cancellationToken);
            }

            if (!await dbContext.Buildings.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding default Hospital Buildings…");
                await dbContext.Buildings.AddRangeAsync(SeedOrgStructureProvider.GetSeedBuildings(), cancellationToken);
            }

            if (!await dbContext.Departments.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding default Hospital Departments…");
                await dbContext.Departments.AddRangeAsync(SeedOrgStructureProvider.GetSeedDepartments(), cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Master Data Seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Master Data.");
            throw;
        }
    }
}
