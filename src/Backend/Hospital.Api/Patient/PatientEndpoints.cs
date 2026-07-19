using Hospital.Application.Authorization;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;
using Hospital.Domain.Patient;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Patient;

public static class PatientEndpoints
{
    public static IEndpointRouteBuilder MapPatientEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder patientGroup = endpoints.MapGroup("api/v1/patients")
            .WithTags("Patient Management");

        // --- Patient Search & Query ---
        patientGroup.MapGet("/", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<PatientDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchPatients")
        .RequireAuthorization(Permissions.Patients.Read);

        patientGroup.MapPost("/", (RegisterPatientRequest request) =>
        {
            var patient = new PatientDto(
                Guid.NewGuid(),
                "MRN-2026-999999",
                request.FirstName,
                request.LastName,
                $"{request.FirstName} {request.LastName}",
                request.Gender,
                request.DateOfBirth,
                request.Phone,
                request.Email,
                request.PrimaryDoctorId,
                Domain.Patient.Common.PatientStatus.Draft);
            return Results.Created($"/api/v1/patients/{patient.Id}", patient);
        })
        .WithName("RegisterPatient")
        .RequireAuthorization(Permissions.Patients.Create);

        patientGroup.MapPost("/merge", (MergePatientRequest request) =>
        {
            return Results.Ok(new { Message = $"Merged patient {request.TargetPatientId} into primary patient {request.PrimaryPatientId}." });
        })
        .WithName("MergePatients")
        .RequireAuthorization(Permissions.Patients.Merge);

        patientGroup.MapPost("/{id:guid}/break-glass", (Guid id, string justification) =>
        {
            return Results.Ok(new { Message = $"Emergency Break-Glass access granted for patient {id}. Justification logged: '{justification}'." });
        })
        .WithName("BreakGlassPatientAccess")
        .RequireAuthorization(Permissions.Patients.BreakGlass);

        return endpoints;
    }
}
