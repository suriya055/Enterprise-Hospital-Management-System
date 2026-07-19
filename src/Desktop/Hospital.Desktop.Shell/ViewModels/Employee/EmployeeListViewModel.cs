using System.Collections.ObjectModel;
using Hospital.Application.Employee.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Employee;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Employee;

public sealed class EmployeeListViewModel : ViewModelBase
{
    private readonly IEmployeeApiClient employeeClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private EmployeeDto? selectedEmployee;

    public EmployeeListViewModel(IEmployeeApiClient employeeClient, IBusyStateService busyState)
    {
        this.employeeClient = employeeClient;
        this.busyState = busyState;

        Employees = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<EmployeeDto> Employees { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public EmployeeDto? SelectedEmployee
    {
        get => selectedEmployee;
        set => SetProperty(ref selectedEmployee, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching hospital workforce…");
        try
        {
            PagedResult<EmployeeDto>? result = await employeeClient.SearchEmployeesAsync(1, 50, SearchFilter, cancellationToken);
            Employees.Clear();
            if (result?.Items != null)
            {
                foreach (EmployeeDto emp in result.Items)
                {
                    Employees.Add(emp);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
