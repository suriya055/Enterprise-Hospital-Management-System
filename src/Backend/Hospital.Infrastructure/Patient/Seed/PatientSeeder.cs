using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Patient.Seed;

public sealed class PatientSeeder(HospitalDbContext dbContext, ILogger<PatientSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.Patients.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Patients…");

                List<Domain.Patient.Patient> seedList = SeedPatientProvider.GetSeedPatients();
                await dbContext.Patients.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Patient Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Patients.");
            throw;
        }
    }
}
