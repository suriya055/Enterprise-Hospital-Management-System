using Hospital.Domain.Authentication;
using Xunit;

namespace Hospital.UnitTests.Authentication;

/// <summary>
/// Tests for UserAccount domain entity: lockout, unlock, login recording.
/// </summary>
public sealed class UserAccountTests
{
    private static UserAccount CreateActiveUser() =>
        new("test@hospital.com", "testuser", DateTimeOffset.UtcNow);

    [Fact]
    public void RecordFailedLogin_IncrementsBadAttemptCount()
    {
        UserAccount user = CreateActiveUser();
        user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), DateTimeOffset.UtcNow);
        Assert.Equal(1, user.FailedLoginCount);
    }

    [Fact]
    public void RecordFailedLogin_LocksAccountAtThreshold()
    {
        UserAccount user = CreateActiveUser();
        DateTimeOffset now = DateTimeOffset.UtcNow;

        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), now);
        }

        Assert.True(user.IsLocked(now));
    }

    [Fact]
    public void RecordSuccessfulLogin_ClearsFailedCountAndLock()
    {
        UserAccount user = CreateActiveUser();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), now);
        user.RecordSuccessfulLogin(now);
        Assert.Equal(0, user.FailedLoginCount);
        Assert.False(user.IsLocked(now));
    }

    [Fact]
    public void IsLocked_ReturnsFalse_WhenLockoutExpired()
    {
        UserAccount user = CreateActiveUser();
        DateTimeOffset lockTime = DateTimeOffset.UtcNow.AddMinutes(-30);

        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), lockTime);
        }

        // 30 minutes later the 15-minute lockout should have expired
        bool isLocked = user.IsLocked(DateTimeOffset.UtcNow);
        Assert.False(isLocked);
    }

    [Fact]
    public void Unlock_ClearsLockoutState()
    {
        UserAccount user = CreateActiveUser();
        DateTimeOffset now = DateTimeOffset.UtcNow;

        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), now);
        }

        Assert.True(user.IsLocked(now));
        user.Unlock(now);
        Assert.False(user.IsLocked(now));
        Assert.Equal(0, user.FailedLoginCount);
    }

    [Fact]
    public void NewUser_IsActiveByDefault()
    {
        UserAccount user = CreateActiveUser();
        Assert.True(user.IsActive);
        Assert.Equal(0, user.FailedLoginCount);
    }

    [Fact]
    public void RecordFailedLogin_ReturnsTrueWhenThresholdReached()
    {
        UserAccount user = CreateActiveUser();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        bool locked = false;

        for (int i = 0; i < 5; i++)
        {
            locked = user.RecordFailedLogin(5, TimeSpan.FromMinutes(15), now);
        }

        Assert.True(locked);
    }
}
