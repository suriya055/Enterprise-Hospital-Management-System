using System.Collections.ObjectModel;
using Hospital.Application.Authorization.Models;
using Hospital.Desktop.Infrastructure.Authorization;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authorization;

public sealed class PermissionCatalogViewModel : ViewModelBase
{
    private readonly IRbacApiClient rbacClient;
    private readonly IBusyStateService busyState;

    public PermissionCatalogViewModel(IRbacApiClient rbacClient, IBusyStateService busyState)
    {
        this.rbacClient = rbacClient;
        this.busyState = busyState;

        Categories = [];
        LoadCatalogCommand = new AsyncRelayCommand(ExecuteLoadCatalogAsync);
    }

    public ObservableCollection<PermissionCategoryDto> Categories { get; }

    public AsyncRelayCommand LoadCatalogCommand { get; }

    private async Task ExecuteLoadCatalogAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading permission catalogue…");
        try
        {
            List<PermissionCategoryDto> list = await rbacClient.GetPermissionCatalogTreeAsync(cancellationToken);
            Categories.Clear();
            foreach (PermissionCategoryDto cat in list)
            {
                Categories.Add(cat);
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Error handling
        }
#pragma warning restore CA1031
    }
}
