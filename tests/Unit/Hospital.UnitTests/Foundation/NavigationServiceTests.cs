using Hospital.Desktop.Infrastructure.Services;
using Hospital.Desktop.Shared.Navigation;
using Xunit;

namespace Hospital.UnitTests.Foundation;

public sealed class NavigationServiceTests
{
    [Fact]
    public void NavigateTo_Should_Update_CurrentLocation_And_CurrentWorkspace()
    {
        var service = new NavigationService();

        service.NavigateTo(WorkspaceId.Patients);

        Assert.Equal(WorkspaceId.Patients, service.CurrentWorkspace);
        Assert.Equal("Patients", service.CurrentLocation);
    }

    [Fact]
    public void NavigateTo_String_Should_Parse_WorkspaceId()
    {
        var service = new NavigationService();

        service.NavigateTo("Doctors");

        Assert.Equal(WorkspaceId.Doctors, service.CurrentWorkspace);
        Assert.Equal("Doctors", service.CurrentLocation);
    }

    [Fact]
    public void NavigateBack_Should_Pop_History_Stack()
    {
        var service = new NavigationService();

        service.NavigateTo(WorkspaceId.Patients);
        service.NavigateTo(WorkspaceId.Billing);

        Assert.True(service.CanNavigateBack);

        service.NavigateBack();

        Assert.Equal(WorkspaceId.Patients, service.CurrentWorkspace);
    }
}
