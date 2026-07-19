using Hospital.Domain.MasterData.Organization;
using Xunit;

namespace Hospital.UnitTests.MasterData;

public sealed class MasterEntityTests
{
    [Fact]
    public void MasterEntity_FormatsCodeUpperSnakeCase_AndSetsDefaults()
    {
        var dept = new Department("dep_cardiology", "Cardiology Department", "Heart care unit");

        Assert.Equal("DEP_CARDIOLOGY", dept.Code);
        Assert.Equal("Cardiology Department", dept.Name);
        Assert.Equal("Heart care unit", dept.Description);
        Assert.True(dept.IsActive);
        Assert.False(dept.IsDeleted);
        Assert.Equal(1, dept.Version);
    }

    [Fact]
    public void SetEffectiveDates_ThrowsException_WhenFromIsAfterTo()
    {
        var dept = new Department("DEP_TEST", "Test Dept", "Desc");
        DateTimeOffset from = DateTimeOffset.UtcNow.AddDays(10);
        DateTimeOffset to = DateTimeOffset.UtcNow;

        Assert.Throws<ArgumentException>(() => dept.SetEffectiveDates(from, to));
    }

    [Fact]
    public void MarkAsDeleted_SetsSoftDeleteFlags()
    {
        var dept = new Department("DEP_TEST", "Test Dept", "Desc");

        dept.MarkAsDeleted("admin_user");

        Assert.True(dept.IsDeleted);
        Assert.False(dept.IsActive);
        Assert.Equal("admin_user", dept.DeletedBy);
        Assert.NotNull(dept.DeletedAt);
        Assert.Equal(2, dept.Version);
    }
}
