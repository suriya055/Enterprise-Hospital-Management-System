using Hospital.Desktop.Infrastructure.Services;
using Xunit;

namespace Hospital.UnitTests.Foundation;

public sealed class NavigationServiceTests
{
    [Fact]
    public void NavigateTo_Should_Update_CurrentLocation()
    {
        var service = new NavigationService();

        service.NavigateTo("Shell");

        Assert.Equal("Shell", service.CurrentLocation);
    }
}
