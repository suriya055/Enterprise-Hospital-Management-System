namespace Hospital.Domain.MasterData.Common;

public abstract class MasterEntity : IMasterDataEntity, ISoftDelete, ITenantScoped
{
    protected MasterEntity()
    {
        Id = Guid.NewGuid();
        Code = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
        DisplayOrder = 0;
        IsActive = true;
        IsDeleted = false;
        Version = 1;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    protected MasterEntity(
        Guid id,
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null,
        string? externalCode = null,
        string? legacyCode = null,
        string? integrationCode = null)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Code = string.IsNullOrWhiteSpace(code) ? throw new ArgumentException("Code cannot be empty.", nameof(code)) : code.Trim().ToUpperInvariant();
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.", nameof(name)) : name.Trim();
        Description = description?.Trim() ?? string.Empty;
        DisplayOrder = displayOrder;
        IsActive = true;
        IsDeleted = false;
        TenantId = tenantId;
        Version = 1;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        ExternalCode = externalCode?.Trim();
        LegacyCode = legacyCode?.Trim();
        IntegrationCode = integrationCode?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; protected set; }

    public string Code { get; protected set; }

    public string Name { get; protected set; }

    public string Description { get; protected set; }

    public int DisplayOrder { get; protected set; }

    public bool IsActive { get; protected set; }

    public bool IsDeleted { get; protected set; }

    public DateTimeOffset? DeletedAt { get; protected set; }

    public string? DeletedBy { get; protected set; }

    public Guid? TenantId { get; protected set; }

    public int Version { get; protected set; }

    public DateTimeOffset? EffectiveFrom { get; protected set; }

    public DateTimeOffset? EffectiveTo { get; protected set; }

    public string? ExternalCode { get; protected set; }

    public string? LegacyCode { get; protected set; }

    public string? IntegrationCode { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; }

    public DateTimeOffset UpdatedAt { get; protected set; }

    public string? CreatedBy { get; protected set; }

    public string? UpdatedBy { get; protected set; }

    public virtual void UpdateMetadata(string name, string description, int displayOrder, string? updatedBy = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.", nameof(name)) : name.Trim();
        Description = description?.Trim() ?? string.Empty;
        DisplayOrder = displayOrder;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public virtual void SetActiveState(bool isActive, string? updatedBy = null)
    {
        IsActive = isActive;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public virtual void SetExternalMappings(string? externalCode, string? legacyCode, string? integrationCode, string? updatedBy = null)
    {
        ExternalCode = externalCode?.Trim();
        LegacyCode = legacyCode?.Trim();
        IntegrationCode = integrationCode?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public virtual void SetEffectiveDates(DateTimeOffset? effectiveFrom, DateTimeOffset? effectiveTo, string? updatedBy = null)
    {
        if (effectiveFrom.HasValue && effectiveTo.HasValue && effectiveFrom > effectiveTo)
        {
            throw new ArgumentException("EffectiveFrom cannot be later than EffectiveTo.");
        }

        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public virtual void MarkAsDeleted(string deletedBy)
    {
        IsDeleted = true;
        IsActive = false;
        DeletedAt = DateTimeOffset.UtcNow;
        DeletedBy = deletedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = deletedBy;
        Version++;
    }
}
