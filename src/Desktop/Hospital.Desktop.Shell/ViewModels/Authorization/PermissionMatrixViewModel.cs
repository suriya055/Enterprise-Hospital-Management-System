using Hospital.Application.Authorization.Models;
using Hospital.Desktop.Infrastructure.Authorization;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authorization;

public sealed class PermissionMatrixViewModel : ViewModelBase
{
    private readonly IRbacApiClient rbacClient;
    private readonly IBusyStateService busyState;

    private PermissionMatrixDto? matrix;

    public PermissionMatrixViewModel(IRbacApiClient rbacClient, IBusyStateService busyState)
    {
        this.rbacClient = rbacClient;
        this.busyState = busyState;

        LoadMatrixCommand = new AsyncRelayCommand(ExecuteLoadMatrixAsync);
    }

    public PermissionMatrixDto? Matrix
    {
        get => matrix;
        private set => SetProperty(ref matrix, value);
    }

    public AsyncRelayCommand LoadMatrixCommand { get; }

    private async Task ExecuteLoadMatrixAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading permission matrix…");
        try
        {
            Matrix = await rbacClient.GetPermissionMatrixAsync(cancellationToken);
        }
#pragma warning disable CA1031
        catch
        {
            // Error handling
        }
#pragma warning restore CA1031
    }
}
