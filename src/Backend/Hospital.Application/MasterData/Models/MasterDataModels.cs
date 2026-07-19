namespace Hospital.Application.MasterData.Models;

public sealed record MasterDataQueryRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null,
    bool? IsActive = null,
    string? SortBy = null,
    bool IsDescending = false);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasNextPage => PageNumber < TotalPages;

    public bool HasPreviousPage => PageNumber > 1;
}

public sealed record MasterDataDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    int DisplayOrder,
    bool IsActive,
    int Version,
    DateTimeOffset? EffectiveFrom,
    DateTimeOffset? EffectiveTo,
    string? ExternalCode,
    string? LegacyCode,
    string? IntegrationCode,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record ImportResult(
    int TotalProcessed,
    int SuccessCount,
    int FailureCount,
    IReadOnlyList<ImportValidationError> Errors);

public sealed record ImportValidationError(
    int RowNumber,
    string PropertyName,
    string ErrorMessage);
