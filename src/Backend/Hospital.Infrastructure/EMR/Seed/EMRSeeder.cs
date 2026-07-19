using Hospital.Domain.Doctor;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.EMR.Seed;

public sealed class EMRSeeder(HospitalDbContext dbContext, ILogger<EMRSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.ClinicalEncounters.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Clinical Encounters…");

                Domain.Patient.Patient? defaultPatient = await dbContext.Patients.FirstOrDefaultAsync(cancellationToken);
                DoctorProfile? defaultDoctor = await dbContext.DoctorProfiles.FirstOrDefaultAsync(cancellationToken);
                Department? defaultDepartment = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);

                Guid patId = defaultPatient?.Id ?? Guid.NewGuid();
                Guid docId = defaultDoctor?.Id ?? Guid.NewGuid();
                Guid depId = defaultDepartment?.Id ?? Guid.NewGuid();

                List<Domain.EMR.ClinicalEncounter> seedList = SeedEMRProvider.GetSeedEncounters(patId, docId, depId);
                await dbContext.ClinicalEncounters.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Clinical Encounter Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Clinical Encounters.");
            throw;
        }
    }
}
