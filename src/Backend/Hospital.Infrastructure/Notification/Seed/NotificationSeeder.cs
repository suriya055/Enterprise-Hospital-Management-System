using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Notification.Seed;

public sealed class NotificationSeeder(HospitalDbContext dbContext, ILogger<NotificationSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.NotificationTemplates.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Notification Templates…");

                await dbContext.NotificationTemplates.AddRangeAsync(SeedNotificationProvider.GetSeedNotificationTemplates(), cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Notification Templates Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Notification Templates.");
            throw;
        }
    }
}
