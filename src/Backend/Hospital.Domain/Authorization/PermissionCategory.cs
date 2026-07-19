namespace Hospital.Domain.Authorization;

/// <summary>
/// Top-level tier in the 4-tier permission hierarchy (e.g. Clinical, Billing, Administration).
/// </summary>
public sealed class PermissionCategory
{
    private readonly List<PermissionGroup> groups = [];

    private PermissionCategory()
    {
    }

    public PermissionCategory(string code, string name, string description, int displayOrder = 0)
    {
        Id = Guid.NewGuid();
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = description.Trim();
        DisplayOrder = displayOrder;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int DisplayOrder { get; private set; }

    public IReadOnlyCollection<PermissionGroup> Groups => groups.AsReadOnly();
}
