namespace Hospital.Domain.Inventory.Common;

public enum InventoryItemStatus
{
    Active = 0,
    LowStock = 1,
    OutOfStock = 2,
    Discontinued = 3,
}

public enum PurchaseOrderStatus
{
    Draft = 0,
    SubmittedToSupplier = 1,
    PartiallyReceived = 2,
    FullyReceived = 3,
    Cancelled = 4,
}

public enum BatchStatus
{
    Available = 0,
    Reserved = 1,
    Quarantined = 2,
    Expired = 3,
    Depleted = 4,
}

public enum StockMovementType
{
    GoodsReceipt = 0,
    PharmacyDepletion = 1,
    LaboratoryDepletion = 2,
    StockTransfer = 3,
    DamageAdjustment = 4,
    ExpiryWriteoff = 5,
    CycleCountAdjustment = 6,
}

public static class PurchaseOrderStatusStateMachine
{
    private static readonly Dictionary<PurchaseOrderStatus, HashSet<PurchaseOrderStatus>> AllowedTransitions = new()
    {
        { PurchaseOrderStatus.Draft, [PurchaseOrderStatus.SubmittedToSupplier, PurchaseOrderStatus.Cancelled] },
        { PurchaseOrderStatus.SubmittedToSupplier, [PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.FullyReceived, PurchaseOrderStatus.Cancelled] },
        { PurchaseOrderStatus.PartiallyReceived, [PurchaseOrderStatus.FullyReceived] },
        { PurchaseOrderStatus.FullyReceived, [] },
        { PurchaseOrderStatus.Cancelled, [] },
    };

    public static bool CanTransition(PurchaseOrderStatus currentStatus, PurchaseOrderStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<PurchaseOrderStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(PurchaseOrderStatus currentStatus, PurchaseOrderStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid purchase order status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}

public static class BatchStatusStateMachine
{
    private static readonly Dictionary<BatchStatus, HashSet<BatchStatus>> AllowedTransitions = new()
    {
        { BatchStatus.Available, [BatchStatus.Reserved, BatchStatus.Quarantined, BatchStatus.Expired, BatchStatus.Depleted] },
        { BatchStatus.Reserved, [BatchStatus.Available, BatchStatus.Depleted] },
        { BatchStatus.Quarantined, [BatchStatus.Available, BatchStatus.Expired, BatchStatus.Depleted] },
        { BatchStatus.Expired, [BatchStatus.Depleted] },
        { BatchStatus.Depleted, [] },
    };

    public static bool CanTransition(BatchStatus currentStatus, BatchStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<BatchStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(BatchStatus currentStatus, BatchStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid batch status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
