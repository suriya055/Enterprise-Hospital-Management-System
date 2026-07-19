namespace Hospital.Domain.Authorization;

/// <summary>
/// Lifecycle state of a permission.
/// </summary>
public enum PermissionState
{
    Active = 1,
    Disabled = 2,
    Preview = 3,
    Deprecated = 4,
}
