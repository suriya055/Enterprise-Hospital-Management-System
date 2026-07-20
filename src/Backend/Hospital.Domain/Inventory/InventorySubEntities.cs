using Hospital.Domain.Inventory.Common;

namespace Hospital.Domain.Inventory;

public sealed class StockBatch
{
    private StockBatch()
    {
        BatchNumber = string.Empty;
        LotNumber = string.Empty;
        Status = BatchStatus.Available;
    }

    public StockBatch(
        Guid inventoryItemId,
        string batchNumber,
        string lotNumber,
        DateTimeOffset expiryDate,
        int quantityReceived,
        Guid? supplierId = null,
        decimal purchasePrice = 0.0m)
    {
        Id = Guid.NewGuid();
        InventoryItemId = inventoryItemId;
        BatchNumber = string.IsNullOrWhiteSpace(batchNumber) ? throw new ArgumentException("Batch number cannot be empty.", nameof(batchNumber)) : batchNumber.Trim().ToUpperInvariant();
        LotNumber = string.IsNullOrWhiteSpace(lotNumber) ? "LOT-GENERAL" : lotNumber.Trim().ToUpperInvariant();
        ExpiryDate = expiryDate;
        QuantityReceived = quantityReceived;
        QuantityRemaining = quantityReceived;
        SupplierId = supplierId;
        PurchasePrice = purchasePrice;
        Status = expiryDate <= DateTimeOffset.UtcNow ? BatchStatus.Expired : BatchStatus.Available;
        ReceivedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid InventoryItemId { get; private set; }

    public string BatchNumber { get; private set; }

    public string LotNumber { get; private set; }

    public DateTimeOffset ExpiryDate { get; private set; }

    public int QuantityReceived { get; private set; }

    public int QuantityRemaining { get; private set; }

    public Guid? SupplierId { get; private set; }

    public decimal PurchasePrice { get; private set; }

    public BatchStatus Status { get; private set; }

    public DateTimeOffset ReceivedAt { get; private set; }

    public void DeductQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity to deduct must be greater than zero.", nameof(quantity));
        }

        if (QuantityRemaining < quantity)
        {
            throw new InvalidOperationException($"Cannot deduct {quantity} units from batch '{BatchNumber}'. Remaining: {QuantityRemaining}.");
        }

        QuantityRemaining -= quantity;
        if (QuantityRemaining == 0)
        {
            BatchStatusStateMachine.ValidateTransition(Status, BatchStatus.Depleted);
            Status = BatchStatus.Depleted;
        }
    }
}

public sealed class PurchaseOrderLineItem
{
    private PurchaseOrderLineItem()
    {
        ItemCode = string.Empty;
        ItemName = string.Empty;
    }

    public PurchaseOrderLineItem(
        Guid purchaseOrderId,
        string itemCode,
        string itemName,
        int quantityOrdered,
        decimal unitPrice,
        decimal taxRate = 0.0m)
    {
        Id = Guid.NewGuid();
        PurchaseOrderId = purchaseOrderId;
        ItemCode = itemCode?.Trim().ToUpperInvariant() ?? string.Empty;
        ItemName = itemName?.Trim() ?? string.Empty;
        QuantityOrdered = quantityOrdered;
        UnitPrice = unitPrice;
        TaxRate = taxRate;
        SubTotal = quantityOrdered * unitPrice;
        TaxAmount = SubTotal * (taxRate / 100.0m);
        TotalLineAmount = SubTotal + TaxAmount;
    }

    public Guid Id { get; private set; }

    public Guid PurchaseOrderId { get; private set; }

    public string ItemCode { get; private set; }

    public string ItemName { get; private set; }

    public int QuantityOrdered { get; private set; }

    public int QuantityReceived { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TaxRate { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal TotalLineAmount { get; private set; }

    public void ReceiveQuantity(int quantity)
    {
        QuantityReceived += quantity;
    }
}

public sealed class GoodsReceipt
{
    private GoodsReceipt()
    {
        ReceiptNumber = string.Empty;
        DeliveryNoteNumber = string.Empty;
    }

    public GoodsReceipt(
        Guid purchaseOrderId,
        string deliveryNoteNumber,
        Guid receivedByEmployeeId)
    {
        Id = Guid.NewGuid();
        PurchaseOrderId = purchaseOrderId;
        ReceiptNumber = $"GRN-2026-{Random.Shared.Next(10000, 99999)}";
        DeliveryNoteNumber = deliveryNoteNumber?.Trim() ?? string.Empty;
        ReceivedByEmployeeId = receivedByEmployeeId;
        ReceivedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PurchaseOrderId { get; private set; }

    public string ReceiptNumber { get; private set; }

    public string DeliveryNoteNumber { get; private set; }

    public Guid ReceivedByEmployeeId { get; private set; }

    public DateTimeOffset ReceivedAt { get; private set; }
}

public sealed class StockMovement
{
    private StockMovement()
    {
        ReferenceNumber = string.Empty;
        MovementType = StockMovementType.GoodsReceipt;
    }

    public StockMovement(
        Guid inventoryItemId,
        StockMovementType movementType,
        int quantityChanged,
        string referenceNumber,
        Guid? performedByEmployeeId = null)
    {
        Id = Guid.NewGuid();
        InventoryItemId = inventoryItemId;
        MovementType = movementType;
        QuantityChanged = quantityChanged;
        ReferenceNumber = referenceNumber?.Trim() ?? string.Empty;
        PerformedByEmployeeId = performedByEmployeeId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid InventoryItemId { get; private set; }

    public StockMovementType MovementType { get; private set; }

    public int QuantityChanged { get; private set; }

    public string ReferenceNumber { get; private set; }

    public Guid? PerformedByEmployeeId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class InventoryTimelineEvent
{
    private InventoryTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public InventoryTimelineEvent(Guid aggregateId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        AggregateId = aggregateId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AggregateId { get; private set; }

    public Guid? InventoryItemId { get; private set; }

    public Guid? PurchaseOrderId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditInventoryChange
{
    private AuditInventoryChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditInventoryChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "InventoryItem";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class InventoryOutboxMessage
{
    private InventoryOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public InventoryOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "INVENTORY_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
