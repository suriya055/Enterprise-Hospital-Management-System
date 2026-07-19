using Hospital.Domain.MasterData.Inventory;
using Hospital.Domain.MasterData.Organization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hospital.Infrastructure.Inventory.Seed;

public sealed class InventorySeeder(HospitalDbContext dbContext, ILogger<InventorySeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!await dbContext.InventoryItems.AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding initial default Inventory Items & Purchase Orders…");

                ItemCategory? defaultCategory = await dbContext.ItemCategories.FirstOrDefaultAsync(cancellationToken);
                Room? defaultWarehouse = await dbContext.Rooms.FirstOrDefaultAsync(cancellationToken);
                Domain.Employee.Employee? defaultEmployee = await dbContext.Employees.FirstOrDefaultAsync(cancellationToken);

                Guid catId = defaultCategory?.Id ?? Guid.NewGuid();
                Guid whId = defaultWarehouse?.Id ?? Guid.NewGuid();
                Guid empId = defaultEmployee?.Id ?? Guid.NewGuid();
                Guid supId = Guid.NewGuid();

                List<Domain.Inventory.InventoryItem> seedItems = SeedInventoryProvider.GetSeedInventoryItems(catId, whId, supId);
                await dbContext.InventoryItems.AddRangeAsync(seedItems, cancellationToken);

                List<Domain.Inventory.PurchaseOrder> seedPOs = SeedInventoryProvider.GetSeedPurchaseOrders(supId, whId, empId);
                await dbContext.PurchaseOrders.AddRangeAsync(seedPOs, cancellationToken);

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Inventory Seeding completed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while seeding Inventory Data.");
            throw;
        }
    }
}
