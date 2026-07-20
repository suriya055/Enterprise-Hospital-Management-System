using Hospital.Application.Authorization;
using Hospital.Application.MasterData.Models;
using Hospital.Application.MasterData.Services;
using Hospital.Domain.MasterData.Organization;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.MasterData;

public static class MasterDataEndpoints
{
    public static IEndpointRouteBuilder MapMasterDataEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("api/v1/masterdata")
            .WithTags("Master Data");

        // --- Hospital Profile ---
        group.MapGet("/hospital-profile", async ([FromServices] IOrganizationMasterService service, CancellationToken ct) =>
        {
            Result<HospitalProfile> result = await service.GetHospitalProfileAsync(ct);
            return ToResult(result);
        })
        .WithName("GetHospitalProfile")
        .RequireAuthorization(Permissions.Organization.Read);

        // --- Departments ---
        group.MapGet("/departments", async (int? pageNumber, int? pageSize, string? searchTerm, bool? isActive, [FromServices] IOrganizationMasterService service, CancellationToken ct) =>
        {
            var request = new MasterDataQueryRequest(pageNumber ?? 1, pageSize ?? 20, searchTerm, isActive);
            Result<PagedResult<Department>> result = await service.GetDepartmentsAsync(request, ct);
            return ToResult(result);
        })
        .WithName("GetDepartments")
        .RequireAuthorization(Permissions.Organization.DepartmentRead);

        group.MapPost("/departments", async (CreateDepartmentApiRequest request, [FromServices] IOrganizationMasterService service, CancellationToken ct) =>
        {
            Result<Department> result = await service.CreateDepartmentAsync(request.Code, request.Name, request.Description, request.ParentDepartmentId, request.DisplayOrder, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/masterdata/departments/{result.Value.Id}", result.Value) : ToProblem(result.Error);
        })
        .WithName("CreateDepartment")
        .RequireAuthorization(Permissions.Organization.DepartmentCreate);

        // --- Rooms ---
        group.MapGet("/rooms", async (int? pageNumber, int? pageSize, string? searchTerm, bool? isActive, [FromServices] IOrganizationMasterService service, CancellationToken ct) =>
        {
            var request = new MasterDataQueryRequest(pageNumber ?? 1, pageSize ?? 20, searchTerm, isActive);
            Result<PagedResult<Room>> result = await service.GetRoomsAsync(request, ct);
            return ToResult(result);
        })
        .WithName("GetRooms")
        .RequireAuthorization(Permissions.Organization.RoomRead);

        // --- Beds ---
        group.MapGet("/beds", async (int? pageNumber, int? pageSize, string? searchTerm, bool? isActive, [FromServices] IOrganizationMasterService service, CancellationToken ct) =>
        {
            var request = new MasterDataQueryRequest(pageNumber ?? 1, pageSize ?? 20, searchTerm, isActive);
            Result<PagedResult<Bed>> result = await service.GetBedsAsync(request, ct);
            return ToResult(result);
        })
        .WithName("GetBeds")
        .RequireAuthorization(Permissions.Organization.BedRead);

        return endpoints;
    }

    private static IResult ToResult<T>(Result<T> result)
    {
        return result.IsSuccess ? Results.Ok(result.Value) : ToProblem(result.Error);
    }

    private static IResult ToProblem(Error error)
    {
        int status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        return Results.Problem(error.Message, statusCode: status, title: error.Code);
    }
}

public sealed record CreateDepartmentApiRequest(
    string Code,
    string Name,
    string Description,
    Guid? ParentDepartmentId = null,
    int DisplayOrder = 0);
