namespace Hospital.Application.Authorization.Abstractions;

/// <summary>
/// Dual-scope caching contract for permission resolution results and version management.
/// </summary>
public interface IPermissionCache
{
    Task<int> GetGlobalPermissionVersionAsync(CancellationToken cancellationToken = default);

    Task<int> GetUserPermissionVersionAsync(Guid userAccountId, CancellationToken cancellationToken = default);

    Task<int> GetPermissionSchemaVersionAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlySet<string>?> GetUserPermissionsAsync(Guid userAccountId, CancellationToken cancellationToken = default);

    Task SetUserPermissionsAsync(Guid userAccountId, IReadOnlySet<string> permissions, CancellationToken cancellationToken = default);

    Task InvalidateGlobalAsync(CancellationToken cancellationToken = default);

    Task InvalidateUserAsync(Guid userAccountId, CancellationToken cancellationToken = default);
}
