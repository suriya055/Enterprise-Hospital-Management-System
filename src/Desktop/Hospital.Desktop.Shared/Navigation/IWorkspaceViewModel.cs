namespace Hospital.Desktop.Shared.Navigation;

/// <summary>
/// Standardized lifecycle contract implemented by all desktop workspace ViewModels.
/// </summary>
public interface IWorkspaceViewModel
{
    /// <summary>The strongly typed identifier of the workspace.</summary>
    WorkspaceId WorkspaceId { get; }

    /// <summary>Display title of the workspace.</summary>
    string Title { get; }

    /// <summary>One-time asynchronous initialization called when the workspace is first activated.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Called every time the workspace comes into focus.</summary>
    Task OnEnterAsync(CancellationToken cancellationToken = default);

    /// <summary>Called when navigating away from the workspace.</summary>
    Task OnLeaveAsync(CancellationToken cancellationToken = default);

    /// <summary>Refreshes the workspace state on-demand.</summary>
    Task RefreshAsync(CancellationToken cancellationToken = default);
}
