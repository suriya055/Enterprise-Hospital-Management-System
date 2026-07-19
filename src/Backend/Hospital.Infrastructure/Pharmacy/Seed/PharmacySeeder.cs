using Hospital.Domain.Doctor;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Pharmacy.Seed;

public sealed class PharmacySeeder(HospitalDbContext dbContext, ILogger<PharmacySeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.PharmacyOrders.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Pharmacy Orders…");

                Domain.Patient.Patient? defaultPatient = await dbContext.Patients.FirstOrDefaultAsync(cancellationToken);
                DoctorProfile? defaultDoctor = await dbContext.DoctorProfiles.FirstOrDefaultAsync(cancellationToken);
                Department? defaultDepartment = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);

                Guid patId = defaultPatient?.Id ?? Guid.NewGuid();
                Guid docId = defaultDoctor?.Id ?? Guid.NewGuid();
                Guid depId = defaultDepartment?.Id ?? Guid.NewGuid();

                List<Domain.Pharmacy.PharmacyOrder> seedList = SeedPharmacyProvider.GetSeedPharmacyOrders(patId, docId, depId);
                await dbContext.PharmacyOrders.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Pharmacy Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Pharmacy Orders.");
            throw;
        }
    }
}
