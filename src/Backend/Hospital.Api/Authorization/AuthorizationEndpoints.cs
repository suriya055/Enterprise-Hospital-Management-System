using System.Security.Claims;
using Hospital.Application.Authorization;
using Hospital.Application.Authorization.Models;
using Hospital.Application.Authorization.Requests;
using Hospital.Application.Authorization.Services;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Authorization;

public static class AuthorizationEndpoints
{
    public static IEndpointRouteBuilder MapAuthorizationEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/rbac").WithTags("Authorization (RBAC)");

        // --- Role Management ---
        group.MapGet("/roles", async (
            [FromServices] RoleService roleService,
            CancellationToken cancellationToken) =>
        {
            Result<List<RoleDto>> result = await roleService.GetRolesAsync(cancellationToken);
            return ToResult(result);
        })
        .WithName("GetRoles")
        .WithSummary("List all system and hospital business roles")
        .Produces<List<RoleDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.Roles.Read);

        group.MapPost("/roles", async (
            [FromBody] CreateRoleRequest request,
            [FromServices] RoleService roleService,
            CancellationToken cancellationToken) =>
        {
            Result<RoleDto> result = await roleService.CreateRoleAsync(request, cancellationToken);
            return ToResult(result);
        })
        .WithName("CreateRole")
        .WithSummary("Create a new hospital role")
        .Produces<RoleDto>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .RequireAuthorization(Permissions.Roles.Create);

        group.MapPost("/roles/{id:guid}/permissions", async (
            Guid id,
            [FromBody] List<string> permissionCodes,
            ClaimsPrincipal principal,
            [FromServices] RoleService roleService,
            CancellationToken cancellationToken) =>
        {
            string userId = GetUserId(principal);
            Result result = await roleService.AssignRolePermissionsAsync(
                new AssignRolePermissionsRequest(id, permissionCodes),
                userId,
                cancellationToken);
            return ToResult(result);
        })
        .WithName("AssignRolePermissions")
        .WithSummary("Grant or revoke permissions assigned to a role")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(Permissions.Roles.AssignPermission);

        // --- User Role Assignments ---
        group.MapPost("/users/{userId:guid}/roles", async (
            Guid userId,
            [FromBody] List<string> roleCodes,
            ClaimsPrincipal principal,
            [FromServices] RoleService roleService,
            CancellationToken cancellationToken) =>
        {
            string currentUserId = GetUserId(principal);
            Result result = await roleService.AssignUserRolesAsync(
                new AssignUserRolesRequest(userId, roleCodes),
                currentUserId,
                cancellationToken);
            return ToResult(result);
        })
        .WithName("AssignUserRoles")
        .WithSummary("Assign roles to a user account (enforces Segregation of Duties)")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(Permissions.Users.AssignRole);

        // --- User Effective Permissions & Version ---
        group.MapGet("/users/me/permissions", async (
            ClaimsPrincipal principal,
            [FromServices] AuthorizationService authService,
            CancellationToken cancellationToken) =>
        {
            Guid userId = Guid.Parse(GetUserId(principal));
            Result<UserPermissionSetDto> result = await authService.GetUserPermissionSetAsync(userId, cancellationToken);
            return ToResult(result);
        })
        .WithName("GetCurrentUserPermissions")
        .WithSummary("Get effective permission set and versions for current user")
        .Produces<UserPermissionSetDto>(StatusCodes.Status200OK)
        .RequireAuthorization();

        group.MapGet("/users/{userId:guid}/permissions", async (
            Guid userId,
            [FromServices] AuthorizationService authService,
            CancellationToken cancellationToken) =>
        {
            Result<UserPermissionSetDto> result = await authService.GetUserPermissionSetAsync(userId, cancellationToken);
            return ToResult(result);
        })
        .WithName("GetUserPermissions")
        .WithSummary("Get effective permission set for a specified user")
        .Produces<UserPermissionSetDto>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.Users.Audit);

        // --- Catalogue & Matrix Queries ---
        group.MapGet("/permissions", async (
            [FromServices] PermissionService permissionService,
            CancellationToken cancellationToken) =>
        {
            Result<List<PermissionDto>> result = await permissionService.GetAllPermissionsAsync(cancellationToken);
            return ToResult(result);
        })
        .WithName("GetPermissions")
        .WithSummary("Query the complete permission catalogue")
        .Produces<List<PermissionDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.Roles.Read);

        group.MapGet("/permissions/categories", async (
            [FromServices] PermissionService permissionService,
            CancellationToken cancellationToken) =>
        {
            Result<List<PermissionCategoryDto>> result = await permissionService.GetPermissionCatalogTreeAsync(cancellationToken);
            return ToResult(result);
        })
        .WithName("GetPermissionCatalogTree")
        .WithSummary("Get 4-tier permission catalogue tree")
        .Produces<List<PermissionCategoryDto>>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.Roles.Read);

        group.MapGet("/permissions/matrix", async (
            [FromServices] PermissionService permissionService,
            CancellationToken cancellationToken) =>
        {
            Result<PermissionMatrixDto> result = await permissionService.GetPermissionMatrixAsync(cancellationToken);
            return ToResult(result);
        })
        .WithName("GetPermissionMatrix")
        .WithSummary("Get Role vs Permission cross-matrix")
        .Produces<PermissionMatrixDto>(StatusCodes.Status200OK)
        .RequireAuthorization(Permissions.Roles.Read);

        // --- Role Hierarchy ---
        group.MapPost("/hierarchy", async (
            [FromBody] RoleHierarchyRequest request,
            [FromServices] RoleService roleService,
            CancellationToken cancellationToken) =>
        {
            Result result = await roleService.AddRoleHierarchyAsync(request, cancellationToken);
            return ToResult(result);
        })
        .WithName("AddRoleHierarchy")
        .WithSummary("Define parent-child role inheritance (enforces cycle prevention)")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .RequireAuthorization(Permissions.Roles.ManageHierarchy);

        return app;
    }

    private static string GetUserId(ClaimsPrincipal principal)
    {
        return principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub")
            ?? throw new InvalidOperationException("User identifier missing from principal.");
    }

    private static IResult ToResult(Result result)
    {
        return result.IsSuccess ? Results.Ok() : ToProblem(result.Error);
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
