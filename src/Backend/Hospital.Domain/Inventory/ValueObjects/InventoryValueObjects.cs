namespace Hospital.Domain.Inventory.ValueObjects;

public sealed record StockQuantityDetails(
    int QuantityOnHand,
    int QuantityAllocated,
    int QuantityAvailable,
    int ReorderLevel,
    int SafetyStock);

public sealed record BatchTraceabilityInfo(
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    int QuantityRemaining);

public sealed record GoodsReceiptSummary(
    string ReceiptNumber,
    DateTimeOffset ReceivedAt,
    Guid ReceivedByEmployeeId);
