using System.Security.Cryptography;
using Hospital.Application.Authentication.Abstractions;

namespace Hospital.Infrastructure.Authentication;

public sealed class SecureTokenGenerator : ISecureTokenGenerator
{
    public string CreateToken(int bytes = 64)
    {
        byte[] tokenBytes = RandomNumberGenerator.GetBytes(bytes);
        return Convert.ToBase64String(tokenBytes)
            .Replace("+", "-", StringComparison.Ordinal)
            .Replace("/", "_", StringComparison.Ordinal)
            .TrimEnd('=');
    }

    public string HashToken(string token)
    {
        byte[] hash = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
