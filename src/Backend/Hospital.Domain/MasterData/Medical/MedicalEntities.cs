using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Medical;

public sealed class MedicalSpecialty : MasterEntity
{
    private MedicalSpecialty()
    {
    }

    public MedicalSpecialty(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class SubSpecialty : MasterEntity
{
    private SubSpecialty()
    {
    }

    public SubSpecialty(
        string code,
        string name,
        string description,
        Guid parentSpecialtyId,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        ParentSpecialtyId = parentSpecialtyId;
    }

    public Guid ParentSpecialtyId { get; private set; }
}

public sealed class MedicalService : MasterEntity
{
    private MedicalService()
    {
    }

    public MedicalService(
        string code,
        string name,
        string description,
        Guid specialtyId,
        decimal basePrice = 0m,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        SpecialtyId = specialtyId;
        BasePrice = basePrice;
    }

    public Guid SpecialtyId { get; private set; }

    public decimal BasePrice { get; private set; }
}

public sealed class VisitType : MasterEntity
{
    private VisitType()
    {
    }

    public VisitType(
        string code,
        string name,
        string description,
        int defaultDurationMinutes = 15,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        DefaultDurationMinutes = defaultDurationMinutes;
    }

    public int DefaultDurationMinutes { get; private set; }
}

public sealed class AdmissionType : MasterEntity
{
    private AdmissionType()
    {
    }

    public AdmissionType(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class DiagnosisCategory : MasterEntity
{
    private DiagnosisCategory()
    {
        IcdCodeVersion = "ICD-10";
    }

    public DiagnosisCategory(
        string code,
        string name,
        string description,
        string icdCodeVersion = "ICD-10",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        IcdCodeVersion = icdCodeVersion?.Trim() ?? "ICD-10";
    }

    public string IcdCodeVersion { get; private set; }
}
