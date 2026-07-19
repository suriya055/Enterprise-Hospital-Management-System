namespace Hospital.Domain.Patient.ValueObjects;

public sealed record PatientName(
    string FirstName,
    string LastName,
    string? MiddleName = null,
    string? Title = null)
{
    public string FullName => string.IsNullOrWhiteSpace(MiddleName)
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleName} {LastName}";
}

public sealed record Demographics(
    string Gender,
    DateTimeOffset DateOfBirth,
    string? BloodGroup = null,
    string? Genotype = null,
    string? MaritalStatus = null,
    string? Religion = null,
    string? PreferredLanguage = "English",
    string? Nationality = null,
    bool IsOrganDonor = false);

public sealed record PatientAddress(
    string? Street,
    string? City,
    string? State,
    string? Country,
    string? PostalCode);

public sealed record ContactDetail(
    string? Email,
    string? Phone,
    bool IsPhoneVerified = false,
    DateTimeOffset? PhoneVerifiedAt = null);

public sealed record CommunicationPreferences(
    string PreferredChannel = "SMS",
    string PreferredTime = "Morning",
    bool MarketingOptOut = true);

public sealed record ClinicalFlags(
    bool AllergyAlert = false,
    bool FallRisk = false,
    bool IsolationRequired = false,
    bool Dnr = false,
    bool HighInfectionRisk = false,
    bool IsVip = false,
    bool IsConfidential = false);
