using System.Security.Claims;
using Hospital.Application.Authorization;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;
using Hospital.Application.Patient.Services;
using Hospital.SharedKernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Patient;

public static class PatientEndpoints
{
    public static IEndpointRouteBuilder MapPatientEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder patientGroup = endpoints.MapGroup("api/v1/patients")
            .WithTags("Master Patient Index (MPI)");

        // Search Patients (MPI Multi-identifier Lookup)
        patientGroup.MapGet("/", async (IPatientCoreService patientService, string? searchTerm, string? genderFilter, string? statusFilter, int? pageNumber, int? pageSize, CancellationToken cancellationToken) =>
        {
            Result<PagedResult<PatientDto>> result = await patientService.SearchPatientsAsync(
                searchTerm,
                genderFilter,
                statusFilter,
                pageNumber ?? 1,
                pageSize ?? 20,
                cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        })
        .WithName("SearchPatients")
        .RequireAuthorization(Permissions.Patients.Read);

        // Get Patient by ID (Full Detail Profile)
        patientGroup.MapGet("/{id:guid}", async (Guid id, IPatientCoreService patientService, CancellationToken cancellationToken) =>
        {
            Result<PatientDetailDto> result = await patientService.GetPatientByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        })
        .WithName("GetPatientById")
        .RequireAuthorization(Permissions.Patients.Read);

        // Pre-Registration Duplicate Check
        patientGroup.MapPost("/check-duplicates", async (CheckDuplicateRequest request, IPatientCoreService patientService, CancellationToken cancellationToken) =>
        {
            Result<List<DuplicateMatchResult>> result = await patientService.CheckDuplicatesAsync(request, cancellationToken);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        })
        .WithName("CheckPatientDuplicates")
        .RequireAuthorization(Permissions.Patients.Read);

        // Register New Patient
        patientGroup.MapPost("/", async (RegisterPatientRequest request, HttpContext httpContext, IPatientCoreService patientService, CancellationToken cancellationToken) =>
        {
            string createdBy = httpContext.User.FindFirstValue(ClaimTypes.Name) ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";
            Result<PatientDto> result = await patientService.RegisterPatientAsync(request, createdBy, cancellationToken);
            return result.IsSuccess
                ? Results.Created($"/api/v1/patients/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("RegisterPatient")
        .RequireAuthorization(Permissions.Patients.Create);

        // Update Patient Demographics
        patientGroup.MapPut("/{id:guid}", async (Guid id, UpdatePatientRequest request, HttpContext httpContext, IPatientCoreService patientService, CancellationToken cancellationToken) =>
        {
            string updatedBy = httpContext.User.FindFirstValue(ClaimTypes.Name) ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";
            Result result = await patientService.UpdatePatientDemographicsAsync(id, request, updatedBy, cancellationToken);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(result.Error);
        })
        .WithName("UpdatePatientDemographics")
        .RequireAuthorization(Permissions.Patients.Update);

        // Merge Duplicate Patients
        patientGroup.MapPost("/merge", async (MergePatientRequest request, IPatientCoreService patientService, CancellationToken cancellationToken) =>
        {
            Result result = await patientService.MergePatientsAsync(request, cancellationToken);
            return result.IsSuccess ? Results.Ok(new { Message = $"Successfully merged target patient {request.TargetPatientId} into primary patient {request.PrimaryPatientId}." }) : Results.BadRequest(result.Error);
        })
        .WithName("MergePatients")
        .RequireAuthorization(Permissions.Patients.Merge);

        return endpoints;
    }
}
