namespace Hospital.Application.Authorization.Abstractions;

/// <summary>
/// Centralized single source of truth for resolving effective user permissions.
/// Evaluates direct roles, inherited roles, feature flags, overrides, and cycle-prevention.
/// </summary>
public interface IPermissionResolver
{
    /// <summary>
    /// Resolves the complete set of effective permission codes for a specified user account.
    /// </summary>
    Task<IReadOnlySet<string>> ResolveEffectivePermissionsAsync(Guid userAccountId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates whether a proposed parent-child role relationship would introduce a circular dependency loop.
    /// </summary>
    Task<bool> WouldCreateHierarchyCycleAsync(Guid parentRoleId, Guid childRoleId, CancellationToken cancellationToken = default);
}
