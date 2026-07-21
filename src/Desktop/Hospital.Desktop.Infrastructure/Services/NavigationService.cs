using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Infrastructure.Services;

public sealed class NavigationService : INavigationService
{
    public event EventHandler? Navigated;

    public string CurrentLocation { get; private set; } = "Dashboard";

    public void NavigateTo(string location)
    {
        if (string.IsNullOrWhiteSpace(location))
        {
            throw new ArgumentException("Navigation location is required.", nameof(location));
        }

        Serilog.Log.Information("[WPF-Navigation] NavigateTo called for location '{Location}'", location);
        CurrentLocation = location;
        Navigated?.Invoke(this, EventArgs.Empty);
    }
}
