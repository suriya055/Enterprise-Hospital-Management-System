using Hospital.Application.Authorization;
using Hospital.Application.Laboratory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Laboratory.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Laboratory;

public static class LabEndpoints
{
    public static IEndpointRouteBuilder MapLaboratoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder labGroup = endpoints.MapGroup("api/v1/laboratory")
            .WithTags("Laboratory Management System (LIS)");

        // --- Search Lab Orders ---
        labGroup.MapGet("/orders", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<LabOrderDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchLabOrders")
        .RequireAuthorization(Permissions.Laboratory.Read);

        labGroup.MapPost("/orders", (CreateLabOrderRequest request) =>
        {
            var order = new LabOrderDto(
                Guid.NewGuid(),
                "LAB-2026-000200",
                request.PatientId,
                request.OrderingDoctorId,
                request.DepartmentId,
                request.MedicalOrderId,
                request.TestCategoryName,
                request.Priority,
                LabOrderStatus.Requested,
                DateTimeOffset.UtcNow,
                null);
            return Results.Created($"/api/v1/laboratory/orders/{order.Id}", order);
        })
        .WithName("CreateLabOrder")
        .RequireAuthorization(Permissions.Laboratory.Read);

        labGroup.MapPut("/orders/{id:guid}/collect-specimen", (Guid id, CollectSpecimenRequest request) =>
        {
            string accessionNumber = $"ACC-2026-{Random.Shared.Next(10000, 99999)}";
            return Results.Ok(new { Message = $"Specimen collected for Lab Order {id}. Accession Barcode: {accessionNumber}.", AccessionNumber = accessionNumber });
        })
        .WithName("CollectSpecimen")
        .RequireAuthorization(Permissions.Laboratory.CollectSpecimen);

        labGroup.MapPut("/orders/{id:guid}/results", (Guid id, EnterLabResultsRequest request) =>
        {
            return Results.Ok(new { Message = $"Entered lab parameter results for order {id} (Test: {request.TestName})." });
        })
        .WithName("EnterLabResults")
        .RequireAuthorization(Permissions.Laboratory.EnterResults);

        labGroup.MapPut("/orders/{id:guid}/results/{resultId:guid}/approve", (Guid id, Guid resultId, Guid pathologistId) =>
        {
            return Results.Ok(new { Message = $"Lab result {resultId} for order {id} verified and approved by Pathologist {pathologistId}." });
        })
        .WithName("ApproveLabResult")
        .RequireAuthorization(Permissions.Laboratory.ApproveResults);

        return endpoints;
    }
}
