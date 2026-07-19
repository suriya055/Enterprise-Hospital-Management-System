using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Pharmacy;

public sealed class DrugCategory : MasterEntity
{
    private DrugCategory()
    {
    }

    public DrugCategory(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class DrugClass : MasterEntity
{
    private DrugClass()
    {
    }

    public DrugClass(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class DosageForm : MasterEntity
{
    private DosageForm()
    {
    }

    public DosageForm(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class AdministrationRoute : MasterEntity
{
    private AdministrationRoute()
    {
    }

    public AdministrationRoute(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class StrengthUnit : MasterEntity
{
    private StrengthUnit()
    {
        Symbol = "mg";
    }

    public StrengthUnit(
        string code,
        string name,
        string description,
        string symbol = "mg",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        Symbol = symbol?.Trim() ?? "mg";
    }

    public string Symbol { get; private set; }
}

public sealed class GenericName : MasterEntity
{
    private GenericName()
    {
    }

    public GenericName(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}
