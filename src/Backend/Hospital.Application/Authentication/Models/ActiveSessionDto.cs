namespace Hospital.Application.Authentication.Models;

public sealed record ActiveSessionDto(
    Guid SessionId,
    string DeviceName,
    string IpAddress,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastSeenAt,
    DateTimeOffset ExpiresAt);
