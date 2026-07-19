namespace Hospital.Application.Authentication.Requests;

public sealed record RevokeSessionRequest(Guid UserAccountId, Guid SessionId, string Reason);
