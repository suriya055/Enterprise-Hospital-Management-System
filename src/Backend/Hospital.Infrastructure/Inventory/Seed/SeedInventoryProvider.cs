using Hospital.Domain.Inventory;

namespace Hospital.Infrastructure.Inventory.Seed;

public static class SeedInventoryProvider
{
    public static List<InventoryItem> GetSeedInventoryItems(
        Guid defaultCategoryId,
        Guid defaultWarehouseId,
        Guid defaultSupplierId)
    {
        var item1 = new InventoryItem(
            itemCode: "INV-MED-001",
            itemName: "Amlodipine Besylate 5mg Tablets",
            itemCategoryId: defaultCategoryId,
            warehouseId: defaultWarehouseId,
            unitOfMeasure: "BOX",
            reorderLevel: 50,
            safetyStock: 20);

        item1.AddBatch("BATCH-2026-AML90", "LOT-998811", DateTimeOffset.UtcNow.AddYears(2), 500, defaultSupplierId, 12.50m);

        var item2 = new InventoryItem(
            itemCode: "INV-LAB-002",
            itemName: "CBC Reagent Test Kit (100 Tests)",
            itemCategoryId: defaultCategoryId,
            warehouseId: defaultWarehouseId,
            unitOfMeasure: "KIT",
            reorderLevel: 10,
            safetyStock: 5);

        item2.AddBatch("BATCH-2026-CBC100", "LOT-445566", DateTimeOffset.UtcNow.AddMonths(18), 50, defaultSupplierId, 120.00m);

        return [item1, item2];
    }

    public static List<PurchaseOrder> GetSeedPurchaseOrders(
        Guid defaultSupplierId,
        Guid defaultWarehouseId,
        Guid defaultEmployeeId)
    {
        var po1 = new PurchaseOrder(
            purchaseOrderNumber: "PO-2026-000101",
            supplierId: defaultSupplierId,
            warehouseId: defaultWarehouseId,
            requestedByEmployeeId: defaultEmployeeId);

        po1.AddLineItem("INV-MED-001", "Amlodipine Besylate 5mg Tablets", 100, 12.50m, 5.0m);
        po1.AddLineItem("INV-LAB-002", "CBC Reagent Test Kit (100 Tests)", 10, 120.00m, 5.0m);
        po1.SubmitToSupplier(defaultEmployeeId);

        return [po1];
    }
}
