using Hospital.Domain.MasterData.Medical;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Doctor.Seed;

public sealed class DoctorSeeder(HospitalDbContext dbContext, ILogger<DoctorSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.DoctorProfiles.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Doctor Profiles…");

                Domain.Employee.Employee? defaultEmp = await dbContext.Employees.FirstOrDefaultAsync(cancellationToken);
                MedicalSpecialty? defaultSpec = await dbContext.MedicalSpecialties.FirstOrDefaultAsync(cancellationToken);

                Guid empId = defaultEmp?.Id ?? Guid.NewGuid();
                Guid specId = defaultSpec?.Id ?? Guid.NewGuid();

                List<Domain.Doctor.DoctorProfile> seedList = SeedDoctorProvider.GetSeedDoctors(empId, specId);
                await dbContext.DoctorProfiles.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Doctor Profile Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Doctor Profiles.");
            throw;
        }
    }
}
