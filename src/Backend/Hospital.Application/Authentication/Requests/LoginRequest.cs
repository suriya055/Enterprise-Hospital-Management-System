namespace Hospital.Application.Authentication.Requests;

public sealed record LoginRequest(string Identifier, string Password, string DeviceName, string IpAddress, bool RememberMe);
