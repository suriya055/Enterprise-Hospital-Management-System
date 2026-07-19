using Hospital.Domain.Inventory.Common;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Inventory;

public sealed class InventoryItem : MasterEntity
{
    private readonly List<StockBatch> batches = [];
    private readonly List<StockMovement> movements = [];
    private readonly List<InventoryTimelineEvent> timelineEvents = [];

    private InventoryItem()
    {
        ItemCode = string.Empty;
        UnitOfMeasure = "PCS";
        Status = InventoryItemStatus.Active;
    }

    public InventoryItem(
        string itemCode,
        string itemName,
        Guid itemCategoryId,
        Guid warehouseId,
        string unitOfMeasure = "BOX",
        int reorderLevel = 10,
        int safetyStock = 5,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), itemCode, itemName, $"Supply Chain Catalog Item {itemCode}", 0, tenantId)
    {
        ItemCode = string.IsNullOrWhiteSpace(itemCode) ? throw new ArgumentException("Item code cannot be empty.", nameof(itemCode)) : itemCode.Trim().ToUpperInvariant();
        ItemCategoryId = itemCategoryId;
        WarehouseId = warehouseId;
        UnitOfMeasure = string.IsNullOrWhiteSpace(unitOfMeasure) ? "BOX" : unitOfMeasure.Trim().ToUpperInvariant();
        ReorderLevel = reorderLevel;
        SafetyStock = safetyStock;
        Status = InventoryItemStatus.Active;

        AddTimelineEvent("ITEM_CREATED", $"Catalog item '{itemName}' ({ItemCode}) created in Warehouse {warehouseId}.");
    }

    public string ItemCode { get; private set; }

    public Guid ItemCategoryId { get; private set; }

    public Guid WarehouseId { get; private set; }

    public string UnitOfMeasure { get; private set; }

    public int ReorderLevel { get; private set; }

    public int SafetyStock { get; private set; }

    public int QuantityOnHand { get; private set; }

    public int QuantityAllocated { get; private set; }

    public int QuantityAvailable => Math.Max(0, QuantityOnHand - QuantityAllocated);

    public InventoryItemStatus Status { get; private set; }

    public IReadOnlyCollection<StockBatch> Batches => batches.AsReadOnly();

    public IReadOnlyCollection<StockMovement> Movements => movements.AsReadOnly();

    public IReadOnlyCollection<InventoryTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public StockBatch AddBatch(string batchNumber, string lotNumber, DateTimeOffset expiryDate, int quantity, Guid? supplierId = null, decimal purchasePrice = 0.0m)
    {
        var batch = new StockBatch(Id, batchNumber, lotNumber, expiryDate, quantity, supplierId, purchasePrice);
        batches.Add(batch);

        QuantityOnHand += quantity;
        UpdateStatus();

        movements.Add(new StockMovement(Id, StockMovementType.GoodsReceipt, quantity, batch.BatchNumber, null));
        AddTimelineEvent("BATCH_ADDED", $"Received batch {batchNumber} (Qty: {quantity}, Expiry: {expiryDate:yyyy-MM-dd}).");
        return batch;
    }

    public void DepleteStock(int quantity, StockMovementType movementType, string referenceNumber, Guid? performedBy = null)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Depletion quantity must be greater than zero.", nameof(quantity));
        }

        if (QuantityAvailable < quantity)
        {
            throw new InvalidOperationException($"Insufficient available stock for item '{Name}'. Available: {QuantityAvailable}, Requested: {quantity}.");
        }

        int remainingToDeplete = quantity;
        foreach (StockBatch batch in batches.Where(b => b.Status == BatchStatus.Available).OrderBy(b => b.ExpiryDate))
        {
            if (remainingToDeplete <= 0)
            {
                break;
            }

            int taken = Math.Min(batch.QuantityRemaining, remainingToDeplete);
            batch.DeductQuantity(taken);
            remainingToDeplete -= taken;
        }

        QuantityOnHand -= quantity;
        UpdateStatus();

        movements.Add(new StockMovement(Id, movementType, -quantity, referenceNumber, performedBy));
        AddTimelineEvent("STOCK_DEPLETED", $"Depleted {quantity} units for {movementType} (Ref: {referenceNumber}).");
    }

    private void UpdateStatus()
    {
        if (QuantityOnHand <= 0)
        {
            Status = InventoryItemStatus.OutOfStock;
        }
        else if (QuantityOnHand <= ReorderLevel)
        {
            Status = InventoryItemStatus.LowStock;
        }
        else
        {
            Status = InventoryItemStatus.Active;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new InventoryTimelineEvent(Id, eventCode, description, performedBy));
    }
}
