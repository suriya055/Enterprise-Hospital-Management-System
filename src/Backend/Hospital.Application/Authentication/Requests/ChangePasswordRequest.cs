namespace Hospital.Application.Authentication.Requests;

public sealed record ChangePasswordRequest(Guid UserAccountId, string CurrentPassword, string NewPassword);
