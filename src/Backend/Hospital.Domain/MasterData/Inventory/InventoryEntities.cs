using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Inventory;

public sealed class ItemCategory : MasterEntity
{
    private ItemCategory()
    {
    }

    public ItemCategory(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class UnitOfMeasure : MasterEntity
{
    private UnitOfMeasure()
    {
        Symbol = "UNIT";
    }

    public UnitOfMeasure(
        string code,
        string name,
        string description,
        string symbol = "UNIT",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        Symbol = symbol?.Trim() ?? "UNIT";
    }

    public string Symbol { get; private set; }
}

public sealed class Manufacturer : MasterEntity
{
    private Manufacturer()
    {
        CountryOfOrigin = string.Empty;
    }

    public Manufacturer(
        string code,
        string name,
        string description,
        string countryOfOrigin = "",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        CountryOfOrigin = countryOfOrigin?.Trim() ?? string.Empty;
    }

    public string CountryOfOrigin { get; private set; }
}

public sealed class Supplier : MasterEntity
{
    private Supplier()
    {
        TaxRegistrationNumber = string.Empty;
        ContactEmail = string.Empty;
        ContactPhone = string.Empty;
    }

    public Supplier(
        string code,
        string name,
        string description,
        string taxRegistrationNumber,
        string contactEmail,
        string contactPhone,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        TaxRegistrationNumber = taxRegistrationNumber?.Trim() ?? string.Empty;
        ContactEmail = contactEmail?.Trim() ?? string.Empty;
        ContactPhone = contactPhone?.Trim() ?? string.Empty;
    }

    public string TaxRegistrationNumber { get; private set; }

    public string ContactEmail { get; private set; }

    public string ContactPhone { get; private set; }
}

public sealed class StorageLocation : MasterEntity
{
    private StorageLocation()
    {
    }

    public StorageLocation(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}
