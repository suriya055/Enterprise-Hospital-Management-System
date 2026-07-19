using Hospital.Domain.Inventory.Common;

namespace Hospital.Application.Inventory.Models;

public sealed record InventoryItemDto(
    Guid Id,
    string ItemCode,
    string ItemName,
    Guid ItemCategoryId,
    Guid WarehouseId,
    string UnitOfMeasure,
    int ReorderLevel,
    int SafetyStock,
    int QuantityOnHand,
    int QuantityAllocated,
    int QuantityAvailable,
    InventoryItemStatus Status);

public sealed record InventoryItemDetailDto(
    Guid Id,
    string ItemCode,
    string ItemName,
    Guid ItemCategoryId,
    Guid WarehouseId,
    string UnitOfMeasure,
    int ReorderLevel,
    int SafetyStock,
    int QuantityOnHand,
    int QuantityAllocated,
    int QuantityAvailable,
    InventoryItemStatus Status,
    IReadOnlyList<StockBatchDto> Batches);

public sealed record StockBatchDto(
    Guid Id,
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    int QuantityReceived,
    int QuantityRemaining,
    Guid? SupplierId,
    decimal PurchasePrice,
    BatchStatus Status,
    DateTimeOffset ReceivedAt);

public sealed record PurchaseOrderDto(
    Guid Id,
    string PurchaseOrderNumber,
    Guid SupplierId,
    Guid WarehouseId,
    Guid RequestedByEmployeeId,
    Guid? ApprovedByEmployeeId,
    PurchaseOrderStatus Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal FreightAmount,
    decimal TotalAmount,
    DateTimeOffset OrderDate,
    DateTimeOffset? ApprovedAt,
    IReadOnlyList<PurchaseOrderLineItemDto> LineItems);

public sealed record PurchaseOrderLineItemDto(
    Guid Id,
    string ItemCode,
    string ItemName,
    int QuantityOrdered,
    int QuantityReceived,
    decimal UnitPrice,
    decimal TaxRate,
    decimal SubTotal,
    decimal TaxAmount,
    decimal TotalLineAmount);

public sealed record GoodsReceiptDto(
    Guid Id,
    string ReceiptNumber,
    string DeliveryNoteNumber,
    Guid ReceivedByEmployeeId,
    DateTimeOffset ReceivedAt);

public sealed record CreateInventoryItemRequest(
    string ItemCode,
    string ItemName,
    Guid ItemCategoryId,
    Guid WarehouseId,
    string UnitOfMeasure = "BOX",
    int ReorderLevel = 10,
    int SafetyStock = 5);

public sealed record AddStockBatchRequest(
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    int Quantity,
    Guid? SupplierId = null,
    decimal PurchasePrice = 0.0m);

public sealed record CreatePurchaseOrderRequest(
    string PurchaseOrderNumber,
    Guid SupplierId,
    Guid WarehouseId,
    Guid RequestedByEmployeeId,
    IReadOnlyList<AddPOLineItemInput>? LineItems = null);

public sealed record AddPOLineItemInput(
    string ItemCode,
    string ItemName,
    int QuantityOrdered,
    decimal UnitPrice,
    decimal TaxRate = 0.0m);

public sealed record ReceiveGoodsRequest(
    string DeliveryNoteNumber,
    Guid ReceivedByEmployeeId,
    IReadOnlyList<ReceivedBatchItemInput> ReceivedItems);

public sealed record ReceivedBatchItemInput(
    string ItemCode,
    int QuantityReceived,
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate);

public sealed record DepleteStockRequest(
    int Quantity,
    StockMovementType MovementType,
    string ReferenceNumber,
    Guid? PerformedBy = null);
