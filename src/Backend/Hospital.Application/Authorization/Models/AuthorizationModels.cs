namespace Hospital.Application.Authorization.Models;

public sealed record RoleDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    bool IsSystemRole,
    bool IsActive,
    DateTimeOffset CreatedAt,
    List<string> AssignedPermissions);

public sealed record PermissionDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    Guid CategoryId,
    Guid GroupId,
    string Action,
    string State);

public sealed record PermissionCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    int DisplayOrder,
    List<PermissionGroupDto> Groups);

public sealed record PermissionGroupDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    List<PermissionDto> Permissions);

public sealed record PermissionMatrixDto(
    List<RoleDto> Roles,
    List<PermissionCategoryDto> Categories,
    Dictionary<string, List<string>> RolePermissionMapping);

public sealed record UserPermissionSetDto(
    Guid UserAccountId,
    int GlobalPermissionVersion,
    int UserPermissionVersion,
    int PermissionSchemaVersion,
    List<string> EffectivePermissions,
    List<string> AssignedRoles);
