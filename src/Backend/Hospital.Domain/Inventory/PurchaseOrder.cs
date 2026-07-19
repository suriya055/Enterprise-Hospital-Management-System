using Hospital.Domain.Inventory.Common;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Inventory;

public sealed class PurchaseOrder : MasterEntity
{
    private readonly List<PurchaseOrderLineItem> lineItems = [];
    private readonly List<GoodsReceipt> goodsReceipts = [];
    private readonly List<InventoryTimelineEvent> timelineEvents = [];

    private PurchaseOrder()
    {
        PurchaseOrderNumber = string.Empty;
        Status = PurchaseOrderStatus.Draft;
    }

    public PurchaseOrder(
        string purchaseOrderNumber,
        Guid supplierId,
        Guid warehouseId,
        Guid requestedByEmployeeId,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), purchaseOrderNumber, $"Purchase Order {purchaseOrderNumber}", "Procurement Purchase Order Aggregate", 0, tenantId)
    {
        PurchaseOrderNumber = string.IsNullOrWhiteSpace(purchaseOrderNumber) ? throw new ArgumentException("PO number cannot be empty.", nameof(purchaseOrderNumber)) : purchaseOrderNumber.Trim().ToUpperInvariant();
        SupplierId = supplierId;
        WarehouseId = warehouseId;
        RequestedByEmployeeId = requestedByEmployeeId;
        Status = PurchaseOrderStatus.Draft;
        OrderDate = DateTimeOffset.UtcNow;

        AddTimelineEvent("PO_CREATED", $"Draft PO {PurchaseOrderNumber} created for Supplier {supplierId}.");
    }

    public string PurchaseOrderNumber { get; private set; }

    public Guid SupplierId { get; private set; }

    public Guid WarehouseId { get; private set; }

    public Guid RequestedByEmployeeId { get; private set; }

    public Guid? ApprovedByEmployeeId { get; private set; }

    public PurchaseOrderStatus Status { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal FreightAmount { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTimeOffset OrderDate { get; private set; }

    public DateTimeOffset? ApprovedAt { get; private set; }

    public IReadOnlyCollection<PurchaseOrderLineItem> LineItems => lineItems.AsReadOnly();

    public IReadOnlyCollection<GoodsReceipt> GoodsReceipts => goodsReceipts.AsReadOnly();

    public IReadOnlyCollection<InventoryTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void AddLineItem(string itemCode, string itemName, int quantityOrdered, decimal unitPrice, decimal taxRate = 0.0m)
    {
        if (Status != PurchaseOrderStatus.Draft)
        {
            throw new InvalidOperationException("Line items can only be added while PO is in Draft status.");
        }

        var item = new PurchaseOrderLineItem(Id, itemCode, itemName, quantityOrdered, unitPrice, taxRate);
        lineItems.Add(item);

        RecalculateTotals();
        AddTimelineEvent("PO_ITEM_ADDED", $"Added PO line item: {itemName} (Qty: {quantityOrdered}, Amount: ${item.TotalLineAmount}).");
    }

    public void SubmitToSupplier(Guid approvedByEmployeeId)
    {
        PurchaseOrderStatusStateMachine.ValidateTransition(Status, PurchaseOrderStatus.SubmittedToSupplier);
        ApprovedByEmployeeId = approvedByEmployeeId;
        ApprovedAt = DateTimeOffset.UtcNow;
        Status = PurchaseOrderStatus.SubmittedToSupplier;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("PO_SUBMITTED", $"PO {PurchaseOrderNumber} approved and submitted to supplier by Employee {approvedByEmployeeId}.");
    }

    public GoodsReceipt RecordGoodsReceipt(string deliveryNoteNumber, Guid receivedByEmployeeId, List<(string ItemCode, int QuantityReceived, string BatchNumber, string LotNumber, DateTimeOffset ExpiryDate)> receivedItems)
    {
        var receipt = new GoodsReceipt(Id, deliveryNoteNumber, receivedByEmployeeId);
        goodsReceipts.Add(receipt);

        foreach (var item in receivedItems)
        {
            PurchaseOrderLineItem? line = lineItems.FirstOrDefault(x => x.ItemCode == item.ItemCode);
            line?.ReceiveQuantity(item.QuantityReceived);
        }

        bool allFullyReceived = lineItems.All(x => x.QuantityReceived >= x.QuantityOrdered);
        if (allFullyReceived)
        {
            PurchaseOrderStatusStateMachine.ValidateTransition(Status, PurchaseOrderStatus.FullyReceived);
            Status = PurchaseOrderStatus.FullyReceived;
        }
        else
        {
            PurchaseOrderStatusStateMachine.ValidateTransition(Status, PurchaseOrderStatus.PartiallyReceived);
            Status = PurchaseOrderStatus.PartiallyReceived;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("GOODS_RECEIVED", $"Received Goods Receipt {receipt.ReceiptNumber} (Delivery Note: {deliveryNoteNumber}). PO Status: {Status}.");
        return receipt;
    }

    private void RecalculateTotals()
    {
        SubTotal = lineItems.Sum(x => x.SubTotal);
        TaxAmount = lineItems.Sum(x => x.TaxAmount);
        TotalAmount = SubTotal + TaxAmount + FreightAmount;
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new InventoryTimelineEvent(Id, eventCode, description, performedBy));
    }
}
