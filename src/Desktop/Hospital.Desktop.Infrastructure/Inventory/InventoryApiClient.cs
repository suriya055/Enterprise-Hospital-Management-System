using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Inventory.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.Inventory;

public interface IInventoryApiClient
{
    Task<PagedResult<InventoryItemDto>?> SearchItemsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<InventoryItemDto?> CreateItemAsync(CreateInventoryItemRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PurchaseOrderDto>?> SearchPurchaseOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<PurchaseOrderDto?> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default);

    Task<GoodsReceiptDto?> ReceiveGoodsAsync(Guid purchaseOrderId, ReceiveGoodsRequest request, CancellationToken cancellationToken = default);
}

public sealed class InventoryApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IInventoryApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<InventoryItemDto>?> SearchItemsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<InventoryItemDto>>($"api/v1/inventory/items?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<InventoryItemDto?> CreateItemAsync(CreateInventoryItemRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/inventory/items", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InventoryItemDto>(cancellationToken: cancellationToken);
    }

    public async Task<PagedResult<PurchaseOrderDto>?> SearchPurchaseOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<PurchaseOrderDto>>($"api/v1/inventory/purchase-orders?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<PurchaseOrderDto?> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/inventory/purchase-orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>(cancellationToken: cancellationToken);
    }

    public async Task<GoodsReceiptDto?> ReceiveGoodsAsync(Guid purchaseOrderId, ReceiveGoodsRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/inventory/purchase-orders/{purchaseOrderId}/receive", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GoodsReceiptDto>(cancellationToken: cancellationToken);
    }
}
