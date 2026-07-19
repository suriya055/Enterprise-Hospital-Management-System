using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hospital.Infrastructure.Persistence;

public sealed class HospitalDbContextFactory : IDesignTimeDbContextFactory<HospitalDbContext>
{
    public HospitalDbContext CreateDbContext(string[] args)
    {
        const string connectionString = "Host=localhost;Port=5432;Database=hospital;Username=hospital;Password=hospital";
        var options = new DbContextOptionsBuilder<HospitalDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new HospitalDbContext(options);
    }
}
