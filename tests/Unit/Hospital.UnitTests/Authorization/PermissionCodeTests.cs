using Hospital.Domain.Authorization;
using Xunit;

namespace Hospital.UnitTests.Authorization;

public sealed class PermissionCodeTests
{
    [Theory]
    [InlineData("PATIENT_READ")]
    [InlineData("patient_read")]
    [InlineData("BILLING_APPROVE_REFUND")]
    public void PermissionCode_FormatsUpperSnakeCase(string input)
    {
        var code = new PermissionCode(input);
        Assert.Equal(input.ToUpperInvariant(), code.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void PermissionCode_ThrowsException_WhenNullOrEmpty(string? input)
    {
        Assert.Throws<ArgumentException>(() => new PermissionCode(input!));
    }

    [Theory]
    [InlineData("PATIENT-READ")]
    [InlineData("PATIENT.READ")]
    [InlineData("PATIENT READ")]
    public void PermissionCode_ThrowsException_WhenInvalidCharacters(string input)
    {
        Assert.Throws<ArgumentException>(() => new PermissionCode(input));
    }
}
