using System.Collections.Concurrent;
using Hospital.Application.Authorization.Abstractions;
using Microsoft.Extensions.Caching.Memory;

namespace Hospital.Application.Authorization.Services;

/// <summary>
/// Dual-scope in-memory permission cache supporting GlobalPermissionVersion and UserPermissionVersion.
/// Integrates with L1 MemoryCache and supports L2 Redis extensions.
/// </summary>
public sealed class PermissionCache(IMemoryCache memoryCache) : IPermissionCache
{
    private static readonly ConcurrentDictionary<Guid, int> UserVersions = new();
    private static int globalVersion = 1;
    private static int schemaVersion = 1;

    public Task<int> GetGlobalPermissionVersionAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(globalVersion);
    }

    public Task<int> GetUserPermissionVersionAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        int version = UserVersions.GetOrAdd(userAccountId, 1);
        return Task.FromResult(version);
    }

    public Task<int> GetPermissionSchemaVersionAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(schemaVersion);
    }

    public Task<IReadOnlySet<string>?> GetUserPermissionsAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        string key = GetCacheKey(userAccountId);
        if (memoryCache.TryGetValue(key, out IReadOnlySet<string>? cached))
        {
            return Task.FromResult(cached);
        }

        return Task.FromResult<IReadOnlySet<string>?>(null);
    }

    public Task SetUserPermissionsAsync(Guid userAccountId, IReadOnlySet<string> permissions, CancellationToken cancellationToken = default)
    {
        string key = GetCacheKey(userAccountId);
        var options = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(10),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
        };

        memoryCache.Set(key, permissions, options);
        return Task.CompletedTask;
    }

    public Task InvalidateGlobalAsync(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref globalVersion);
        return Task.CompletedTask;
    }

    public Task InvalidateUserAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        UserVersions.AddOrUpdate(userAccountId, 1, (_, current) => current + 1);
        string key = GetCacheKey(userAccountId);
        memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    private static string GetCacheKey(Guid userAccountId) => $"rbac:perms:{userAccountId}";
}
