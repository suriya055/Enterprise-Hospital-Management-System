using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Authorization.Models;
using Hospital.Domain.Authorization;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Authorization.Services;

public sealed class PermissionService(
    IPermissionRepository permissionRepository,
    IRoleRepository roleRepository)
{
    public async Task<Result<List<PermissionDto>>> GetAllPermissionsAsync(CancellationToken cancellationToken = default)
    {
        List<Permission> permissions = await permissionRepository.GetAllAsync(cancellationToken);
        List<PermissionDto> dtos = permissions.Select(MapToDto).ToList();
        return Result<List<PermissionDto>>.Success(dtos);
    }

    public async Task<Result<List<PermissionCategoryDto>>> GetPermissionCatalogTreeAsync(CancellationToken cancellationToken = default)
    {
        List<PermissionCategory> categories = await permissionRepository.GetCategoriesWithGroupsAsync(cancellationToken);
        List<Permission> allPermissions = await permissionRepository.GetAllAsync(cancellationToken);

        List<PermissionCategoryDto> categoryDtos = [];

        foreach (PermissionCategory cat in categories.OrderBy(c => c.DisplayOrder))
        {
            List<PermissionGroupDto> groupDtos = [];
            foreach (PermissionGroup group in cat.Groups)
            {
                List<PermissionDto> permDtos = allPermissions
                    .Where(p => p.GroupId == group.Id)
                    .Select(MapToDto)
                    .ToList();

                groupDtos.Add(new PermissionGroupDto(group.Id, group.Code, group.Name, group.Description, permDtos));
            }

            categoryDtos.Add(new PermissionCategoryDto(cat.Id, cat.Code, cat.Name, cat.Description, cat.DisplayOrder, groupDtos));
        }

        return Result<List<PermissionCategoryDto>>.Success(categoryDtos);
    }

    public async Task<Result<PermissionMatrixDto>> GetPermissionMatrixAsync(CancellationToken cancellationToken = default)
    {
        List<Role> roles = await roleRepository.GetAllAsync(cancellationToken);
        Result<List<PermissionCategoryDto>> catalogResult = await GetPermissionCatalogTreeAsync(cancellationToken);

        var mapping = new Dictionary<string, List<string>>();

        foreach (Role role in roles)
        {
            List<Permission> perms = await permissionRepository.GetPermissionsByRoleIdsAsync([role.Id], cancellationToken);
            mapping[role.Code] = perms.Select(p => p.Code).ToList();
        }

        List<RoleDto> roleDtos = roles.Select(r => new RoleDto(
            r.Id,
            r.Code,
            r.Name,
            r.Description,
            r.IsSystemRole,
            r.IsActive,
            r.CreatedAt,
            mapping.GetValueOrDefault(r.Code, []))).ToList();

        var matrix = new PermissionMatrixDto(roleDtos, catalogResult.Value, mapping);
        return Result<PermissionMatrixDto>.Success(matrix);
    }

    private static PermissionDto MapToDto(Permission p) =>
        new(p.Id, p.Code, p.Name, p.Description, p.CategoryId, p.GroupId, p.Action, p.State.ToString());
}
