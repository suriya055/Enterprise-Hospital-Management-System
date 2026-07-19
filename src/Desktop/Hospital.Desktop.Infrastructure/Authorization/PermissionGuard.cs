namespace Hospital.Desktop.Infrastructure.Authorization;

public interface IPermissionGuard
{
    bool HasPermission(string permissionCode);

    bool HasRole(string roleCode);

    void SetUserPermissions(IEnumerable<string> permissions, IEnumerable<string> roles);

    void Clear();
}

public sealed class PermissionGuard : IPermissionGuard
{
    private readonly HashSet<string> currentPermissions = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> currentRoles = new(StringComparer.OrdinalIgnoreCase);

    public bool HasPermission(string permissionCode)
    {
        if (string.IsNullOrWhiteSpace(permissionCode))
        {
            return true;
        }

        return currentPermissions.Contains(permissionCode);
    }

    public bool HasRole(string roleCode)
    {
        if (string.IsNullOrWhiteSpace(roleCode))
        {
            return true;
        }

        return currentRoles.Contains(roleCode);
    }

    public void SetUserPermissions(IEnumerable<string> permissions, IEnumerable<string> roles)
    {
        currentPermissions.Clear();
        foreach (string p in permissions)
        {
            currentPermissions.Add(p);
        }

        currentRoles.Clear();
        foreach (string r in roles)
        {
            currentRoles.Add(r);
        }
    }

    public void Clear()
    {
        currentPermissions.Clear();
        currentRoles.Clear();
    }
}
