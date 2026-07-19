namespace Hospital.Application.Authorization.Requests;

public sealed record CreateRoleRequest(string Code, string Name, string Description, bool IsSystemRole = false);

public sealed record UpdateRoleRequest(string Name, string Description);

public sealed record AssignRolePermissionsRequest(Guid RoleId, List<string> PermissionCodes);

public sealed record AssignUserRolesRequest(Guid UserAccountId, List<string> RoleCodes);

public sealed record RoleHierarchyRequest(Guid ParentRoleId, Guid ChildRoleId);

public sealed record BulkAssignRequest(List<Guid> UserAccountIds, List<string> RoleCodes);
