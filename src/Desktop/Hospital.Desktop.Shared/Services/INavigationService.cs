using Hospital.Desktop.Shared.Navigation;

namespace Hospital.Desktop.Shared.Services;

public interface INavigationService
{
    event EventHandler? Navigated;

    string CurrentLocation { get; }

    WorkspaceId CurrentWorkspace { get; }

    bool CanNavigateBack { get; }

    void NavigateTo(string location);

    void NavigateTo(WorkspaceId workspaceId);

    void NavigateBack();

    void ClearHistory();
}
