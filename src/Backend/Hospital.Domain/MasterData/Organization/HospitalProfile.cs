using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Organization;

public sealed class HospitalProfile : MasterEntity
{
    private HospitalProfile()
    {
        RegistrationNumber = string.Empty;
        LicenseNumber = string.Empty;
        TaxId = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        Website = string.Empty;
        TimeZone = "UTC";
        CurrencyCode = "USD";
        OperationalStatus = "OPERATIONAL";
    }

    public HospitalProfile(
        string code,
        string name,
        string description,
        string registrationNumber,
        string licenseNumber,
        string taxId,
        string email,
        string phone,
        string website,
        string timeZone = "UTC",
        string currencyCode = "USD",
        string operationalStatus = "OPERATIONAL",
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, 0, tenantId)
    {
        RegistrationNumber = registrationNumber?.Trim() ?? string.Empty;
        LicenseNumber = licenseNumber?.Trim() ?? string.Empty;
        TaxId = taxId?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
        Phone = phone?.Trim() ?? string.Empty;
        Website = website?.Trim() ?? string.Empty;
        TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "UTC" : timeZone;
        CurrencyCode = string.IsNullOrWhiteSpace(currencyCode) ? "USD" : currencyCode.ToUpperInvariant();
        OperationalStatus = string.IsNullOrWhiteSpace(operationalStatus) ? "OPERATIONAL" : operationalStatus.ToUpperInvariant();
    }

    public string RegistrationNumber { get; private set; }

    public string LicenseNumber { get; private set; }

    public string TaxId { get; private set; }

    public string Email { get; private set; }

    public string Phone { get; private set; }

    public string Website { get; private set; }

    public string TimeZone { get; private set; }

    public string CurrencyCode { get; private set; }

    public string OperationalStatus { get; private set; }

    public string? LogoUrl { get; private set; }

    public string? EmergencyPhone { get; private set; }

    public void UpdateProfile(
        string name,
        string description,
        string registrationNumber,
        string licenseNumber,
        string taxId,
        string email,
        string phone,
        string website,
        string timeZone,
        string currencyCode,
        string operationalStatus,
        string? emergencyPhone = null,
        string? logoUrl = null,
        string? updatedBy = null)
    {
        UpdateMetadata(name, description, DisplayOrder, updatedBy);
        RegistrationNumber = registrationNumber?.Trim() ?? string.Empty;
        LicenseNumber = licenseNumber?.Trim() ?? string.Empty;
        TaxId = taxId?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
        Phone = phone?.Trim() ?? string.Empty;
        Website = website?.Trim() ?? string.Empty;
        TimeZone = timeZone;
        CurrencyCode = currencyCode.ToUpperInvariant();
        OperationalStatus = operationalStatus.ToUpperInvariant();
        EmergencyPhone = emergencyPhone?.Trim();
        LogoUrl = logoUrl?.Trim();
    }
}
