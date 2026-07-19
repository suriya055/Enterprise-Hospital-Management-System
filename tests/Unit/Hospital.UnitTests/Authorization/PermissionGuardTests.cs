using Hospital.Desktop.Infrastructure.Authorization;
using Xunit;

namespace Hospital.UnitTests.Authorization;

public sealed class PermissionGuardTests
{
    [Fact]
    public void HasPermission_ReturnsTrue_WhenPermissionSet()
    {
        var guard = new PermissionGuard();
        guard.SetUserPermissions(["PATIENT_READ", "PATIENT_CREATE"], ["DOCTOR"]);

        Assert.True(guard.HasPermission("PATIENT_READ"));
        Assert.True(guard.HasPermission("patient_read")); // Case insensitive
        Assert.False(guard.HasPermission("BILLING_APPROVE"));
    }

    [Fact]
    public void HasRole_ReturnsTrue_WhenRoleSet()
    {
        var guard = new PermissionGuard();
        guard.SetUserPermissions(["PATIENT_READ"], ["DOCTOR"]);

        Assert.True(guard.HasRole("DOCTOR"));
        Assert.True(guard.HasRole("doctor"));
        Assert.False(guard.HasRole("CASHIER"));
    }
}
