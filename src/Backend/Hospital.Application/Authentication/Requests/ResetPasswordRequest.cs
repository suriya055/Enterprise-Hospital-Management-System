namespace Hospital.Application.Authentication.Requests;

public sealed record ResetPasswordRequest(string Token, string NewPassword);
