using Hospital.Domain.Doctor;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Laboratory.Seed;

public sealed class LaboratorySeeder(HospitalDbContext dbContext, ILogger<LaboratorySeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.LabOrders.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Laboratory Orders…");

                Domain.Patient.Patient? defaultPatient = await dbContext.Patients.FirstOrDefaultAsync(cancellationToken);
                DoctorProfile? defaultDoctor = await dbContext.DoctorProfiles.FirstOrDefaultAsync(cancellationToken);
                Department? defaultDepartment = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);

                Guid patId = defaultPatient?.Id ?? Guid.NewGuid();
                Guid docId = defaultDoctor?.Id ?? Guid.NewGuid();
                Guid depId = defaultDepartment?.Id ?? Guid.NewGuid();

                List<Domain.Laboratory.LabOrder> seedList = SeedLaboratoryProvider.GetSeedLabOrders(patId, docId, depId);
                await dbContext.LabOrders.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Laboratory Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Laboratory Orders.");
            throw;
        }
    }
}
