namespace Hospital.Application.Authentication.Requests;

public sealed record RefreshTokenRequest(string RefreshToken, string DeviceName, string IpAddress);
