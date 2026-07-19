using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Laboratory;

public sealed class LabTestCategory : MasterEntity
{
    private LabTestCategory()
    {
    }

    public LabTestCategory(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class SampleType : MasterEntity
{
    private SampleType()
    {
        ContainerType = "TUBE";
    }

    public SampleType(
        string code,
        string name,
        string description,
        string containerType = "TUBE",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        ContainerType = string.IsNullOrWhiteSpace(containerType) ? "TUBE" : containerType.ToUpperInvariant();
    }

    public string ContainerType { get; private set; }
}

public sealed class SpecimenType : MasterEntity
{
    private SpecimenType()
    {
    }

    public SpecimenType(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class LabTestPanel : MasterEntity
{
    private LabTestPanel()
    {
    }

    public LabTestPanel(
        string code,
        string name,
        string description,
        Guid labTestCategoryId,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        LabTestCategoryId = labTestCategoryId;
    }

    public Guid LabTestCategoryId { get; private set; }
}
