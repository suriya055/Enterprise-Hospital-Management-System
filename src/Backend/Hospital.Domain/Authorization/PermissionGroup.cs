namespace Hospital.Domain.Authorization;

/// <summary>
/// Second tier in the 4-tier permission hierarchy (e.g. Patient Records within Clinical).
/// </summary>
public sealed class PermissionGroup
{
    private PermissionGroup()
    {
    }

    public PermissionGroup(Guid categoryId, string code, string name, string description)
    {
        Id = Guid.NewGuid();
        CategoryId = categoryId;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = description.Trim();
    }

    public Guid Id { get; private set; }

    public Guid CategoryId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public PermissionCategory? Category { get; private set; }
}
