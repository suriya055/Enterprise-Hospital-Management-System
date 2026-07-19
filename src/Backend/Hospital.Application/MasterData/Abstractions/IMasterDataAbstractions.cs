using Hospital.Application.MasterData.Models;

namespace Hospital.Application.MasterData.Abstractions;

public interface IReferenceValidator
{
    Task<bool> CanDeleteMasterRecordAsync(string entityType, Guid entityId, CancellationToken cancellationToken = default);

    Task<bool> CanDeactivateMasterRecordAsync(string entityType, Guid entityId, CancellationToken cancellationToken = default);
}

public interface ILookupRegistry
{
    Task<IReadOnlyList<MasterDataDto>> GetLookupAsync(string masterType, CancellationToken cancellationToken = default);

    Task InvalidateLookupAsync(string masterType, CancellationToken cancellationToken = default);
}

public interface ILookupCache
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
