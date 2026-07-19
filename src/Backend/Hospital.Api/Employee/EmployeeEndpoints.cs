using Hospital.Application.Authorization;
using Hospital.Application.Employee.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Employee;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Employee;

public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder empGroup = endpoints.MapGroup("api/v1/employees")
            .WithTags("Employee Management");

        // --- Employee Search & Query ---
        empGroup.MapGet("/", (int? pageNumber, int? pageSize, string? searchTerm, bool? isActive) =>
        {
            var paged = new PagedResult<EmployeeDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchEmployees")
        .RequireAuthorization(Permissions.Employee.Read);

        empGroup.MapPost("/", (CreateEmployeeRequest request) =>
        {
            var emp = new EmployeeDto(
                Guid.NewGuid(),
                "EMP-2026-0099",
                request.FirstName,
                request.LastName,
                $"{request.FirstName} {request.LastName}",
                request.OfficialEmail,
                request.OfficialPhone,
                request.PrimaryDepartmentId,
                request.DesignationId,
                null,
                null,
                Domain.Employee.Common.EmployeeStatus.Draft,
                request.JoinDate);
            return Results.Created($"/api/v1/employees/{emp.Id}", emp);
        })
        .WithName("CreateEmployee")
        .RequireAuthorization(Permissions.Employee.Create);

        // --- User Account Provisioning & Security ---
        RouteGroupBuilder userGroup = endpoints.MapGroup("api/v1/users")
            .WithTags("User Security & Provisioning");

        userGroup.MapPost("/provision", (ProvisionUserRequest request) =>
        {
            return Results.Ok(new { Message = $"User account '{request.Username}' provisioned successfully for employee {request.EmployeeId}." });
        })
        .WithName("ProvisionUserAccount")
        .RequireAuthorization(Permissions.Users.Create);

        userGroup.MapPost("/{id:guid}/lock", (Guid id) =>
        {
            return Results.Ok(new { Message = $"User account {id} locked." });
        })
        .WithName("LockUserAccount")
        .RequireAuthorization(Permissions.Users.Lock);

        userGroup.MapPost("/{id:guid}/unlock", (Guid id) =>
        {
            return Results.Ok(new { Message = $"User account {id} unlocked." });
        })
        .WithName("UnlockUserAccount")
        .RequireAuthorization(Permissions.Users.Unlock);

        return endpoints;
    }
}
