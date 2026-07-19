using Hospital.Application.Authorization;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Pharmacy.Models;
using Hospital.Domain.Pharmacy.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Pharmacy;

public static class PharmacyEndpoints
{
    public static IEndpointRouteBuilder MapPharmacyEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder pharmacyGroup = endpoints.MapGroup("api/v1/pharmacy")
            .WithTags("Pharmacy Management System (PMS)");

        // --- Search Pharmacy Orders ---
        pharmacyGroup.MapGet("/orders", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<PharmacyOrderDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchPharmacyOrders")
        .RequireAuthorization(Permissions.Pharmacy.Read);

        pharmacyGroup.MapPost("/orders", (CreatePharmacyOrderRequest request) =>
        {
            var order = new PharmacyOrderDto(
                Guid.NewGuid(),
                "PHARM-2026-000200",
                request.PatientId,
                request.DoctorProfileId,
                request.DepartmentId,
                request.PrescriptionId,
                request.MedicationName,
                request.Dosage,
                request.Frequency,
                request.DurationDays,
                request.Priority,
                PharmacyOrderStatus.Received,
                DateTimeOffset.UtcNow,
                null);
            return Results.Created($"/api/v1/pharmacy/orders/{order.Id}", order);
        })
        .WithName("CreatePharmacyOrder")
        .RequireAuthorization(Permissions.Pharmacy.Read);

        pharmacyGroup.MapPut("/orders/{id:guid}/verify", (Guid id, VerifyPrescriptionRequest request) =>
        {
            return Results.Ok(new { Message = $"Pharmacy Order {id} clinically verified by Pharmacist {request.PharmacistId}." });
        })
        .WithName("VerifyPrescription")
        .RequireAuthorization(Permissions.Pharmacy.Verify);

        pharmacyGroup.MapPut("/orders/{id:guid}/dispense", (Guid id, DispenseMedicationRequest request) =>
        {
            return Results.Ok(new { Message = $"Dispensed {request.QuantityDispensed} units of {request.SubstitutedDrugName ?? "prescribed drug"} (Batch: {request.BatchNumber}) for order {id}." });
        })
        .WithName("DispenseMedication")
        .RequireAuthorization(Permissions.Pharmacy.Dispense);

        pharmacyGroup.MapPut("/orders/{id:guid}/handover", (Guid id, RecordHandoverRequest request) =>
        {
            return Results.Ok(new { Message = $"Handed over medication for order {id} to {request.RecipientName}. Counseling complete." });
        })
        .WithName("RecordPatientHandover")
        .RequireAuthorization(Permissions.Pharmacy.Handover);

        return endpoints;
    }
}
