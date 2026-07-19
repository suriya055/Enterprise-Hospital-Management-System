using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Organization;

public sealed class Department : MasterEntity
{
    private Department()
    {
    }

    public Department(
        string code,
        string name,
        string description,
        Guid? parentDepartmentId = null,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        ParentDepartmentId = parentDepartmentId;
    }

    public Guid? ParentDepartmentId { get; private set; }

    public string? DepartmentHeadName { get; private set; }

    public string? ContactEmail { get; private set; }

    public string? ContactExtension { get; private set; }

    public void AssignParentDepartment(Guid? parentDepartmentId, string? updatedBy = null)
    {
        if (parentDepartmentId == Id)
        {
            throw new InvalidOperationException("Department cannot be its own parent.");
        }

        ParentDepartmentId = parentDepartmentId;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public void UpdateContactDetails(string? headName, string? email, string? extension, string? updatedBy = null)
    {
        DepartmentHeadName = headName?.Trim();
        ContactEmail = email?.Trim();
        ContactExtension = extension?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }
}
