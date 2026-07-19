namespace Hospital.Application.Authentication.Requests;

public sealed record LogoutRequest(Guid SessionId, string RefreshToken);
