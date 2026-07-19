using Hospital.Application.Inventory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Inventory.Services;

public interface IExpiryTrackingEngine
{
    Task<IReadOnlyList<StockBatchDto>> ScanNearExpiryBatchesAsync(int daysThreshold = 60, CancellationToken cancellationToken = default);
}

public interface IInventoryService
{
    Task<Result<PagedResult<InventoryItemDto>>> SearchItemsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<InventoryItemDetailDto>> GetItemByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<InventoryItemDto>> CreateItemAsync(CreateInventoryItemRequest request, CancellationToken cancellationToken = default);

    Task<Result<StockBatchDto>> AddBatchAsync(Guid itemId, AddStockBatchRequest request, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<PurchaseOrderDto>>> SearchPurchaseOrdersAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<PurchaseOrderDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default);

    Task<Result<GoodsReceiptDto>> ReceiveGoodsAsync(Guid purchaseOrderId, ReceiveGoodsRequest request, CancellationToken cancellationToken = default);
}
