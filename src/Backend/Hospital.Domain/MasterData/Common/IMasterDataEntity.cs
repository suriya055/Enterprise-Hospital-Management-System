namespace Hospital.Domain.MasterData.Common;

public interface IMasterDataEntity
{
    Guid Id { get; }

    string Code { get; }

    string Name { get; }

    string Description { get; }

    int DisplayOrder { get; }

    bool IsActive { get; }

    int Version { get; }

    DateTimeOffset? EffectiveFrom { get; }

    DateTimeOffset? EffectiveTo { get; }

    string? ExternalCode { get; }

    string? LegacyCode { get; }

    string? IntegrationCode { get; }
}
