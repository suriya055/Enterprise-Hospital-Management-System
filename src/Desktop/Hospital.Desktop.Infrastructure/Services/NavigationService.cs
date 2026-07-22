using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Infrastructure.Services;

public sealed class NavigationService : INavigationService
{
    private readonly Stack<WorkspaceId> historyStack = new();

    public event EventHandler? Navigated;

    public string CurrentLocation => CurrentWorkspace.ToString();

    public WorkspaceId CurrentWorkspace { get; private set; } = WorkspaceId.Dashboard;

    public bool CanNavigateBack => historyStack.Count > 0;

    public void NavigateTo(string location)
    {
        if (Enum.TryParse<WorkspaceId>(location, true, out WorkspaceId parsedWorkspace))
        {
            NavigateTo(parsedWorkspace);
        }
        else
        {
            Serilog.Log.Warning("[WPF-Navigation] Unknown location string '{Location}'. Defaulting to Dashboard.", location);
            NavigateTo(WorkspaceId.Dashboard);
        }
    }

    public void NavigateTo(WorkspaceId workspaceId)
    {
        if (CurrentWorkspace == workspaceId)
        {
            return;
        }

        // Don't push authentication/login screens onto operational history stack
        if (IsMainWorkspace(CurrentWorkspace))
        {
            historyStack.Push(CurrentWorkspace);
        }

        Serilog.Log.Information("[WPF-Navigation] Navigating to Workspace {WorkspaceId} (HistoryDepth={HistoryDepth})", workspaceId, historyStack.Count);
        CurrentWorkspace = workspaceId;
        Navigated?.Invoke(this, EventArgs.Empty);
    }

    public void NavigateBack()
    {
        if (historyStack.TryPop(out WorkspaceId previousWorkspace))
        {
            Serilog.Log.Information("[WPF-Navigation] Navigating Back to Workspace {PreviousWorkspace}", previousWorkspace);
            CurrentWorkspace = previousWorkspace;
            Navigated?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ClearHistory()
    {
        historyStack.Clear();
    }

    private static bool IsMainWorkspace(WorkspaceId workspaceId)
    {
        return workspaceId is not (WorkspaceId.Login or WorkspaceId.ForgotPassword or WorkspaceId.ResetPassword or WorkspaceId.ChangePassword or WorkspaceId.SessionExpired);
    }
}
