using System.Collections.ObjectModel;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.MasterData;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.MasterData;

public sealed class MasterDataDashboardViewModel : ViewModelBase
{
    private readonly IMasterDataApiClient masterDataClient;
    private readonly IBusyStateService busyState;

    private MasterDataDto? hospitalProfile;

    public MasterDataDashboardViewModel(IMasterDataApiClient masterDataClient, IBusyStateService busyState)
    {
        this.masterDataClient = masterDataClient;
        this.busyState = busyState;

        Departments = [];
        LoadDashboardCommand = new AsyncRelayCommand(ExecuteLoadDashboardAsync);
    }

    public MasterDataDto? HospitalProfile
    {
        get => hospitalProfile;
        private set => SetProperty(ref hospitalProfile, value);
    }

    public ObservableCollection<MasterDataDto> Departments { get; }

    public AsyncRelayCommand LoadDashboardCommand { get; }

    private async Task ExecuteLoadDashboardAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading Master Data Foundation…");
        try
        {
            HospitalProfile = await masterDataClient.GetHospitalProfileAsync(cancellationToken);
            PagedResult<MasterDataDto>? deptResult = await masterDataClient.GetDepartmentsAsync(1, 50, null, cancellationToken);

            Departments.Clear();
            if (deptResult?.Items != null)
            {
                foreach (MasterDataDto dept in deptResult.Items)
                {
                    Departments.Add(dept);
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
