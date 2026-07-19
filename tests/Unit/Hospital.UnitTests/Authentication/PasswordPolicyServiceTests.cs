using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Services;
using Hospital.SharedKernel.Results;
using Microsoft.Extensions.Options;
using Xunit;

namespace Hospital.UnitTests.Authentication;

/// <summary>
/// Tests for PasswordPolicyService covering all five policy rules.
/// </summary>
public sealed class PasswordPolicyServiceTests
{
    private static PasswordPolicyService CreateService(PasswordPolicyOptions? policy = null)
    {
        policy ??= new PasswordPolicyOptions
        {
            MinimumLength = 12,
            RequireUppercase = true,
            RequireLowercase = true,
            RequireNumber = true,
            RequireSpecialCharacter = true,
        };

        var options = new AuthenticationOptions { PasswordPolicy = policy };
        return new PasswordPolicyService(Options.Create(options));
    }

    [Theory]
    [InlineData("Short1!A")]
    [InlineData("nouppercase1!aaa")]
    [InlineData("NOLOWERCASE1!AAA")]
    [InlineData("NoNumberAAA!abc")]
    [InlineData("NoSpecialChar1abc")]
    public void Validate_RejectsInvalidPassword(string password)
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate(password);
        Assert.True(result.IsFailure);
    }

    [Theory]
    [InlineData("ValidP@ss1word!")]
    [InlineData("C0mplex#P@ssword")]
    [InlineData("Str0ng!Pa$$word2")]
    public void Validate_AcceptsValidPassword(string password)
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate(password);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_FailsOnTooShortPassword()
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate("Sh0rt!aB");
        Assert.True(result.IsFailure);
        Assert.Contains("12", result.Error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_FailsWhenUppercaseRequired_ButMissing()
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate("nouppercase1!abc");
        Assert.True(result.IsFailure);
        Assert.Contains("uppercase", result.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_FailsWhenLowercaseRequired_ButMissing()
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate("NOLOWERCASE1!ABCABC");
        Assert.True(result.IsFailure);
        Assert.Contains("lowercase", result.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_FailsWhenNumberRequired_ButMissing()
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate("NoNumberHere!abc");
        Assert.True(result.IsFailure);
        Assert.Contains("number", result.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_FailsWhenSpecialCharRequired_ButMissing()
    {
        PasswordPolicyService service = CreateService();
        Result result = service.Validate("NoSpecialChar1abc");
        Assert.True(result.IsFailure);
        Assert.Contains("special", result.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_Succeeds_WhenPolicyDisabled()
    {
        var policy = new PasswordPolicyOptions
        {
            MinimumLength = 8,
            RequireUppercase = false,
            RequireLowercase = false,
            RequireNumber = false,
            RequireSpecialCharacter = false,
        };

        PasswordPolicyService service = CreateService(policy);
        Result result = service.Validate("simplepassword");
        Assert.True(result.IsSuccess);
    }
}
