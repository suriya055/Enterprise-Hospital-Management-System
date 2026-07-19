namespace Hospital.Desktop.Shared.Services;

public interface INavigationService
{
    event EventHandler? Navigated;

    string CurrentLocation { get; }

    void NavigateTo(string location);
}
