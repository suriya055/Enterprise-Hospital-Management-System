using Hospital.Domain.Doctor;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Appointment.Seed;

public sealed class AppointmentSeeder(HospitalDbContext dbContext, ILogger<AppointmentSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.Appointments.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Appointments…");

                Domain.Patient.Patient? defaultPatient = await dbContext.Patients.FirstOrDefaultAsync(cancellationToken);
                DoctorProfile? defaultDoctor = await dbContext.DoctorProfiles.FirstOrDefaultAsync(cancellationToken);
                Department? defaultDepartment = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);

                Guid patId = defaultPatient?.Id ?? Guid.NewGuid();
                Guid docId = defaultDoctor?.Id ?? Guid.NewGuid();
                Guid depId = defaultDepartment?.Id ?? Guid.NewGuid();

                List<Domain.Appointment.Appointment> seedList = SeedAppointmentProvider.GetSeedAppointments(patId, docId, depId);
                await dbContext.Appointments.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Appointment Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Appointments.");
            throw;
        }
    }
}
