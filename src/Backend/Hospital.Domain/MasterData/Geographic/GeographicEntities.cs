using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Geographic;

public sealed class Country : MasterEntity
{
    private Country()
    {
        IsoCode2 = string.Empty;
        IsoCode3 = string.Empty;
        PhonePrefix = string.Empty;
    }

    public Country(
        string code,
        string name,
        string description,
        string isoCode2,
        string isoCode3,
        string phonePrefix,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        IsoCode2 = isoCode2?.Trim().ToUpperInvariant() ?? string.Empty;
        IsoCode3 = isoCode3?.Trim().ToUpperInvariant() ?? string.Empty;
        PhonePrefix = phonePrefix?.Trim() ?? string.Empty;
    }

    public string IsoCode2 { get; private set; }

    public string IsoCode3 { get; private set; }

    public string PhonePrefix { get; private set; }
}

public sealed class StateMaster : MasterEntity
{
    private StateMaster()
    {
    }

    public StateMaster(
        string code,
        string name,
        string description,
        Guid countryId,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        CountryId = countryId;
    }

    public Guid CountryId { get; private set; }
}

public sealed class CityMaster : MasterEntity
{
    private CityMaster()
    {
    }

    public CityMaster(
        string code,
        string name,
        string description,
        Guid stateId,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        StateId = stateId;
    }

    public Guid StateId { get; private set; }
}

public sealed class CurrencyMaster : MasterEntity
{
    private CurrencyMaster()
    {
        Symbol = "$";
    }

    public CurrencyMaster(
        string code,
        string name,
        string description,
        string symbol = "$",
        int decimalPlaces = 2,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        Symbol = symbol?.Trim() ?? "$";
        DecimalPlaces = decimalPlaces;
    }

    public string Symbol { get; private set; }

    public int DecimalPlaces { get; private set; }
}

public sealed class LanguageMaster : MasterEntity
{
    private LanguageMaster()
    {
        IetfTag = "en-US";
    }

    public LanguageMaster(
        string code,
        string name,
        string description,
        string ietfTag = "en-US",
        bool isRightToLeft = false,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        IetfTag = ietfTag?.Trim() ?? "en-US";
        IsRightToLeft = isRightToLeft;
    }

    public string IetfTag { get; private set; }

    public bool IsRightToLeft { get; private set; }
}
