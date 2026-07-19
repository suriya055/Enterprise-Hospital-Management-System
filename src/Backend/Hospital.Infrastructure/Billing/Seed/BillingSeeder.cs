using Hospital.Domain.Doctor;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Billing.Seed;

public sealed class BillingSeeder(HospitalDbContext dbContext, ILogger<BillingSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.BillingInvoices.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Billing Invoices…");

                Domain.Patient.Patient? defaultPatient = await dbContext.Patients.FirstOrDefaultAsync(cancellationToken);
                DoctorProfile? defaultDoctor = await dbContext.DoctorProfiles.FirstOrDefaultAsync(cancellationToken);
                Department? defaultDepartment = await dbContext.Departments.FirstOrDefaultAsync(cancellationToken);

                Guid patId = defaultPatient?.Id ?? Guid.NewGuid();
                Guid docId = defaultDoctor?.Id ?? Guid.NewGuid();
                Guid depId = defaultDepartment?.Id ?? Guid.NewGuid();

                List<Domain.Billing.BillingInvoice> seedList = SeedBillingProvider.GetSeedBillingInvoices(patId, docId, depId);
                await dbContext.BillingInvoices.AddRangeAsync(seedList, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Billing Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Billing Invoices.");
            throw;
        }
    }
}
