using Hospital.Application.Authorization;
using Hospital.Application.Inventory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Inventory.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Inventory;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder inventoryGroup = endpoints.MapGroup("api/v1/inventory")
            .WithTags("Inventory & Procurement Subsystem");

        // --- Search Inventory Items ---
        inventoryGroup.MapGet("/items", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<InventoryItemDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchInventoryItems")
        .RequireAuthorization(Permissions.Inventory.Read);

        inventoryGroup.MapPost("/items", (CreateInventoryItemRequest request) =>
        {
            var item = new InventoryItemDto(
                Guid.NewGuid(),
                request.ItemCode,
                request.ItemName,
                request.ItemCategoryId,
                request.WarehouseId,
                request.UnitOfMeasure,
                request.ReorderLevel,
                request.SafetyStock,
                0,
                0,
                0,
                InventoryItemStatus.Active);
            return Results.Created($"/api/v1/inventory/items/{item.Id}", item);
        })
        .WithName("CreateInventoryItem")
        .RequireAuthorization(Permissions.Inventory.ManageItems);

        inventoryGroup.MapGet("/purchase-orders", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<PurchaseOrderDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchPurchaseOrders")
        .RequireAuthorization(Permissions.Inventory.Read);

        inventoryGroup.MapPost("/purchase-orders", (CreatePurchaseOrderRequest request) =>
        {
            var po = new PurchaseOrderDto(
                Guid.NewGuid(),
                request.PurchaseOrderNumber,
                request.SupplierId,
                request.WarehouseId,
                request.RequestedByEmployeeId,
                null,
                PurchaseOrderStatus.Draft,
                150.0m,
                7.5m,
                0.0m,
                157.5m,
                DateTimeOffset.UtcNow,
                null,
                []);
            return Results.Created($"/api/v1/inventory/purchase-orders/{po.Id}", po);
        })
        .WithName("CreatePurchaseOrder")
        .RequireAuthorization(Permissions.Inventory.CreatePO);

        inventoryGroup.MapPost("/purchase-orders/{id:guid}/receive", (Guid id, ReceiveGoodsRequest request) =>
        {
            var grn = new GoodsReceiptDto(
                Guid.NewGuid(),
                "GRN-2026-990011",
                request.DeliveryNoteNumber,
                request.ReceivedByEmployeeId,
                DateTimeOffset.UtcNow);
            return Results.Ok(grn);
        })
        .WithName("ReceiveGoods")
        .RequireAuthorization(Permissions.Inventory.ReceiveGoods);

        return endpoints;
    }
}
