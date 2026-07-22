namespace Hospital.Desktop.Infrastructure.Authentication;

public record UserSession(
    Guid UserAccountId,
    string UserName,
    string UserRole,
    string AccessToken,
    string RefreshToken,
    IReadOnlyList<string> Permissions,
    string HospitalName,
    string DepartmentName,
    string WorkstationId,
    DateTime CreatedAtUtc);
