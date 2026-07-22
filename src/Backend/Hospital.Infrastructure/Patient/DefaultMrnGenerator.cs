using Hospital.Application.Patient.Abstractions;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Patient;

public sealed class DefaultMrnGenerator : IMrnGenerator
{
    private readonly HospitalDbContext dbContext;

    public DefaultMrnGenerator(HospitalDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<string> GenerateMrnAsync(CancellationToken cancellationToken = default)
    {
        int year = DateTime.UtcNow.Year;
        int count = await dbContext.Patients.CountAsync(cancellationToken);
        int nextSequence = count + 1;
        return $"HOSP-{year}-{nextSequence:D6}";
    }
}
