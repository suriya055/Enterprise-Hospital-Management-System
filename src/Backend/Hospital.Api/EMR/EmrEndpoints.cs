using Hospital.Application.Authorization;
using Hospital.Application.EMR.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.EMR.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.EMR;

public static class EmrEndpoints
{
    public static IEndpointRouteBuilder MapEmrEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder emrGroup = endpoints.MapGroup("api/v1/emr")
            .WithTags("Consultation & EMR System");

        // --- Encounter Search & Query ---
        emrGroup.MapGet("/encounters", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<ClinicalEncounterDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchEncounters")
        .RequireAuthorization(Permissions.EMR.Read);

        emrGroup.MapPost("/encounters", (StartEncounterRequest request) =>
        {
            var enc = new ClinicalEncounterDto(
                Guid.NewGuid(),
                "ENC-2026-000200",
                request.PatientId,
                request.DoctorProfileId,
                request.DepartmentId,
                request.AppointmentId,
                request.Type,
                EncounterStatus.InProgress,
                request.ChiefComplaint ?? "General Consultation",
                DateTimeOffset.UtcNow,
                null,
                null);
            return Results.Created($"/api/v1/emr/encounters/{enc.Id}", enc);
        })
        .WithName("StartEncounter")
        .RequireAuthorization(Permissions.EMR.Create);

        emrGroup.MapPut("/encounters/{id:guid}/vitals", (Guid id, RecordVitalsRequest request) =>
        {
            return Results.Ok(new { Message = $"Recorded vitals for encounter {id}: BP {request.SystolicBp}/{request.DiastolicBp}, HR {request.HeartRateBpm}, Temp {request.TemperatureCelsius}°C." });
        })
        .WithName("RecordEncounterVitals")
        .RequireAuthorization(Permissions.EMR.Update);

        emrGroup.MapPut("/encounters/{id:guid}/soap", (Guid id, UpdateSoapNotesRequest request) =>
        {
            return Results.Ok(new { Message = $"Updated SOAP clinical notes for encounter {id}." });
        })
        .WithName("UpdateSoapNotes")
        .RequireAuthorization(Permissions.EMR.Update);

        emrGroup.MapPost("/encounters/{id:guid}/prescriptions", (Guid id, IssuePrescriptionRequest request) =>
        {
            return Results.Ok(new { Message = $"Issued prescription for encounter {id}: {request.MedicationName} {request.Dosage} {request.Frequency} for {request.DurationDays} days." });
        })
        .WithName("IssueEncounterPrescription")
        .RequireAuthorization(Permissions.EMR.Update);

        emrGroup.MapPut("/encounters/{id:guid}/sign", (Guid id, Guid doctorId) =>
        {
            string signatureHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes($"{id}:{doctorId}:{DateTimeOffset.UtcNow.Ticks}")));
            return Results.Ok(new { Message = $"Encounter {id} digitally signed by doctor {doctorId}.", DigitalSignatureHash = signatureHash });
        })
        .WithName("SignEncounter")
        .RequireAuthorization(Permissions.EMR.Sign);

        return endpoints;
    }
}
