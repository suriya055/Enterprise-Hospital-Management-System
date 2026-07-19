using Hospital.Application.Authorization;
using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Doctor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Doctor;

public static class DoctorEndpoints
{
    public static IEndpointRouteBuilder MapDoctorEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder doctorGroup = endpoints.MapGroup("api/v1/doctors")
            .WithTags("Doctor Management");

        // --- Doctor Directory & Query ---
        doctorGroup.MapGet("/", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<DoctorProfileDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchDoctors")
        .RequireAuthorization(Permissions.Doctors.Read);

        doctorGroup.MapPost("/", (CreateDoctorProfileRequest request) =>
        {
            var doc = new DoctorProfileDto(
                Guid.NewGuid(),
                request.EmployeeId,
                request.DoctorCode,
                request.MedicalCouncilRegistrationNumber,
                request.LicensingBoard,
                request.PrimarySpecialtyId,
                request.OpdFee,
                request.OpdFee / 2,
                Domain.Doctor.Common.DoctorCredentialStatus.Pending);
            return Results.Created($"/api/v1/doctors/{doc.Id}", doc);
        })
        .WithName("CreateDoctorProfile")
        .RequireAuthorization(Permissions.Doctors.Create);

        doctorGroup.MapPut("/{id:guid}/privileges", (Guid id, string privilegeCode, string grantedBy) =>
        {
            return Results.Ok(new { Message = $"Granted clinical privilege '{privilegeCode}' to doctor {id}." });
        })
        .WithName("GrantDoctorPrivilege")
        .RequireAuthorization(Permissions.Doctors.AssignPrivilege);

        doctorGroup.MapPut("/{id:guid}/fees", (Guid id, UpdateDoctorFeeRequest request) =>
        {
            return Results.Ok(new { Message = $"Updated consultation fees for doctor {id} to OPD: {request.OpdFee:C}, Follow-up: {request.FollowUpFee:C}." });
        })
        .WithName("UpdateDoctorFees")
        .RequireAuthorization(Permissions.Doctors.Update);

        return endpoints;
    }
}
