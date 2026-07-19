using Hospital.Infrastructure.Authentication;
using Xunit;

namespace Hospital.UnitTests.Authentication;

/// <summary>
/// Tests for SecureTokenGenerator — CSPRNG token generation and SHA-256 hashing.
/// </summary>
public sealed class SecureTokenGeneratorTests
{
    private readonly SecureTokenGenerator generator = new();

    [Fact]
    public void CreateToken_ReturnsNonEmptyString()
    {
        string token = generator.CreateToken();
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void CreateToken_ReturnsUrlSafeBase64()
    {
        string token = generator.CreateToken();

        // URL-safe base64 uses - and _ instead of + and /
        Assert.DoesNotContain("+", token, StringComparison.Ordinal);
        Assert.DoesNotContain("/", token, StringComparison.Ordinal);
        Assert.DoesNotContain("=", token, StringComparison.Ordinal);
    }

    [Fact]
    public void CreateToken_ProducesUniqueTokens()
    {
        string token1 = generator.CreateToken();
        string token2 = generator.CreateToken();
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void HashToken_ProducesConsistentHexString()
    {
        const string token = "test-token";
        string hash1 = generator.HashToken(token);
        string hash2 = generator.HashToken(token);
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashToken_ProducesDifferentHashForDifferentInput()
    {
        string hash1 = generator.HashToken("token-a");
        string hash2 = generator.HashToken("token-b");
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void HashToken_Returns64CharacterHexString()
    {
        // SHA-256 produces 32 bytes = 64 hex chars
        string hash = generator.HashToken("any-token");
        Assert.Equal(64, hash.Length);
        Assert.Matches("^[0-9A-F]+$", hash);
    }
}
