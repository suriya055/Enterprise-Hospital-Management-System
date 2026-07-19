using Hospital.Infrastructure.Authentication;
using Xunit;

namespace Hospital.UnitTests.Authentication;

/// <summary>
/// Tests for BcryptPasswordHasher: hash/verify round-trip and security properties.
/// </summary>
public sealed class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher hasher = new();

    [Fact]
    public void HashPassword_ReturnsNonEmptyString()
    {
        string hash = hasher.HashPassword("MyPassword1!");
        Assert.False(string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void HashPassword_ProducesDifferentHashesForSamePassword()
    {
        string hash1 = hasher.HashPassword("MyPassword1!");
        string hash2 = hasher.HashPassword("MyPassword1!");

        // BCrypt uses random salt so same password produces different hashes
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueForCorrectPassword()
    {
        string hash = hasher.HashPassword("CorrectP@ss1");
        bool verified = hasher.VerifyPassword("CorrectP@ss1", hash);
        Assert.True(verified);
    }

    [Fact]
    public void VerifyPassword_ReturnsFalseForIncorrectPassword()
    {
        string hash = hasher.HashPassword("CorrectP@ss1");
        bool verified = hasher.VerifyPassword("WrongPassword!", hash);
        Assert.False(verified);
    }

    [Fact]
    public void VerifyPassword_ReturnsFalseForEmptyPassword()
    {
        string hash = hasher.HashPassword("CorrectP@ss1");
        bool verified = hasher.VerifyPassword(string.Empty, hash);
        Assert.False(verified);
    }

    [Fact]
    public void HashPassword_StartsWithBCryptPrefix()
    {
        string hash = hasher.HashPassword("MyP@ssword1");

        // BCrypt hashes begin with $2a$, $2b$, or $2y$
        Assert.StartsWith("$2", hash, StringComparison.Ordinal);
    }
}
