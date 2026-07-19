using Hospital.Domain.Inventory;
using Hospital.Domain.Inventory.Common;
using Xunit;

namespace Hospital.UnitTests.Inventory;

public class InventoryItemTests
{
    [Fact]
    public void CreateInventoryItem_InitializesWithActiveStatusAndZeroStock()
    {
        // Arrange & Act
        Guid categoryId = Guid.NewGuid();
        Guid warehouseId = Guid.NewGuid();

        var item = new InventoryItem(
            itemCode: "INV-MED-9001",
            itemName: "Paracetamol 500mg Tablets",
            itemCategoryId: categoryId,
            warehouseId: warehouseId,
            unitOfMeasure: "BOX",
            reorderLevel: 20,
            safetyStock: 10);

        // Assert
        Assert.Equal("INV-MED-9001", item.ItemCode);
        Assert.Equal("Paracetamol 500mg Tablets", item.Name);
        Assert.Equal(categoryId, item.ItemCategoryId);
        Assert.Equal(warehouseId, item.WarehouseId);
        Assert.Equal(0, item.QuantityOnHand);
        Assert.Equal(0, item.QuantityAvailable);
        Assert.Equal(InventoryItemStatus.Active, item.Status);
        Assert.Single(item.TimelineEvents);
    }

    [Fact]
    public void AddBatch_IncreasesQuantityOnHandAndAvailableStock()
    {
        // Arrange
        var item = new InventoryItem(
            itemCode: "INV-MED-9002",
            itemName: "Ibuprofen 400mg",
            itemCategoryId: Guid.NewGuid(),
            warehouseId: Guid.NewGuid(),
            reorderLevel: 10);

        // Act
        StockBatch batch = item.AddBatch("BATCH-2026-IBU1", "LOT-123", DateTimeOffset.UtcNow.AddYears(1), 100, null, 15.0m);

        // Assert
        Assert.Equal(100, item.QuantityOnHand);
        Assert.Equal(100, item.QuantityAvailable);
        Assert.Equal(InventoryItemStatus.Active, item.Status);
        Assert.Single(item.Batches);
        Assert.Equal("BATCH-2026-IBU1", batch.BatchNumber);
    }

    [Fact]
    public void DepleteStock_DeductsFromBatchesAndRecalculatesStatus()
    {
        // Arrange
        var item = new InventoryItem(
            itemCode: "INV-MED-9003",
            itemName: "Amoxicillin 250mg",
            itemCategoryId: Guid.NewGuid(),
            warehouseId: Guid.NewGuid(),
            reorderLevel: 30);

        item.AddBatch("B1", "L1", DateTimeOffset.UtcNow.AddMonths(6), 50);

        // Act
        item.DepleteStock(30, StockMovementType.PharmacyDepletion, "REF-DISP-001");

        // Assert
        Assert.Equal(20, item.QuantityOnHand);
        Assert.Equal(20, item.QuantityAvailable);
        Assert.Equal(InventoryItemStatus.LowStock, item.Status);
        Assert.Equal(2, item.Movements.Count);
    }

    [Fact]
    public void PurchaseOrder_FullGoodsReceipt_TransitionsToFullyReceived()
    {
        // Arrange
        Guid supplierId = Guid.NewGuid();
        Guid warehouseId = Guid.NewGuid();
        Guid employeeId = Guid.NewGuid();

        var po = new PurchaseOrder("PO-2026-9001", supplierId, warehouseId, employeeId);
        po.AddLineItem("INV-MED-9001", "Paracetamol", 100, 10.0m);
        po.SubmitToSupplier(employeeId);

        // Act
        var receivedItems = new List<(string ItemCode, int QuantityReceived, string BatchNumber, string LotNumber, DateTimeOffset ExpiryDate)>
        {
            ("INV-MED-9001", 100, "BATCH-FULL", "LOT-FULL", DateTimeOffset.UtcNow.AddYears(2)),
        };

        GoodsReceipt grn = po.RecordGoodsReceipt("DN-998811", employeeId, receivedItems);

        // Assert
        Assert.Equal(PurchaseOrderStatus.FullyReceived, po.Status);
        Assert.Single(po.GoodsReceipts);
        Assert.Equal("DN-998811", grn.DeliveryNoteNumber);
    }
}
