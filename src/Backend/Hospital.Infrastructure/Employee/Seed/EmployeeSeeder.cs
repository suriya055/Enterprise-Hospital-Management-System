using Hospital.Domain.MasterData.HumanResources;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Employee.Seed;

public sealed class EmployeeSeeder(HospitalDbContext dbContext, ILogger<EmployeeSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.Employees.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Employees…");

                Department? defaultDept = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);
                JobTitle? defaultDesignation = await dbContext.JobTitles.FirstOrDefaultAsync(cancellationToken);

                Guid deptId = defaultDept?.Id ?? Guid.NewGuid();
                Guid desigId = defaultDesignation?.Id ?? Guid.NewGuid();

                List<Domain.Employee.Employee> seedList = SeedEmployeeProvider.GetSeedEmployees(deptId, desigId);
                await dbContext.Employees.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Employee Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Employees.");
            throw;
        }
    }
}
