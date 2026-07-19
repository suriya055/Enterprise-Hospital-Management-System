namespace Hospital.Domain.Employee.ValueObjects;

public sealed record PersonalInformation(
    string FirstName,
    string LastName,
    string? MiddleName = null,
    string? Gender = "UNSPECIFIED",
    DateTimeOffset? DateOfBirth = null,
    string? Nationality = null,
    string? MaritalStatus = null)
{
    public string FullName => string.IsNullOrWhiteSpace(MiddleName)
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleName} {LastName}";
}

public sealed record GovernmentIdentity(
    string? SsnNationalId = null,
    string? PassportNumber = null,
    string? TaxId = null);

public sealed record LicenseDetail(
    string LicenseType,
    string LicenseNumber,
    string GoverningBoard,
    DateTimeOffset IssueDate,
    DateTimeOffset ExpiryDate)
{
    public bool IsExpired => DateTimeOffset.UtcNow > ExpiryDate;

    public bool IsExpiringSoon(int daysThreshold = 30) => !IsExpired && ExpiryDate <= DateTimeOffset.UtcNow.AddDays(daysThreshold);
}
