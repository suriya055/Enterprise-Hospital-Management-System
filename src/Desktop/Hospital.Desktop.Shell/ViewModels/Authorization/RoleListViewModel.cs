using System.Collections.ObjectModel;
using Hospital.Application.Authorization.Models;
using Hospital.Desktop.Infrastructure.Authorization;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authorization;

public sealed class RoleListViewModel : ViewModelBase
{
    private readonly IRbacApiClient rbacClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private RoleDto? selectedRole;
    private string errorMessage = string.Empty;
    private bool hasError;

    public RoleListViewModel(IRbacApiClient rbacClient, IBusyStateService busyState)
    {
        this.rbacClient = rbacClient;
        this.busyState = busyState;

        Roles = [];
        LoadRolesCommand = new AsyncRelayCommand(ExecuteLoadRolesAsync);
    }

    public ObservableCollection<RoleDto> Roles { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public RoleDto? SelectedRole
    {
        get => selectedRole;
        set => SetProperty(ref selectedRole, value);
    }

    public string ErrorMessage
    {
        get => errorMessage;
        private set => SetProperty(ref errorMessage, value);
    }

    public bool HasError
    {
        get => hasError;
        private set => SetProperty(ref hasError, value);
    }

    public AsyncRelayCommand LoadRolesCommand { get; }

    private async Task ExecuteLoadRolesAsync(CancellationToken cancellationToken)
    {
        HasError = false;
        using IDisposable busyHandle = busyState.Begin("Loading roles…");
        try
        {
            List<RoleDto> list = await rbacClient.GetRolesAsync(cancellationToken);
            Roles.Clear();
            foreach (RoleDto role in list)
            {
                Roles.Add(role);
            }
        }
#pragma warning disable CA1031
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            HasError = true;
        }
#pragma warning restore CA1031
    }
}
