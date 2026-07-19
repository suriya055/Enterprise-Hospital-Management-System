namespace Hospital.Application.Authentication.Responses;

public sealed record ForgotPasswordResponse(bool Accepted, string? ResetToken, DateTimeOffset? ExpiresAt);
