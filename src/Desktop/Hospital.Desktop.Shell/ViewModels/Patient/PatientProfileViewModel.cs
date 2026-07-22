using System.Windows.Input;
using Hospital.Application.Patient.Models;
using Hospital.Desktop.Infrastructure.Patient;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Patient;

public sealed class PatientProfileViewModel : ViewModelBase
{
    private readonly IPatientApiClient patientApiClient;
    private readonly IBusyStateService busyState;

    private PatientDetailDto? patientDetail;

    public PatientProfileViewModel(IPatientApiClient patientApiClient, IBusyStateService busyState)
    {
        this.patientApiClient = patientApiClient;
        this.busyState = busyState;

        CloseCommand = new RelayCommand(ExecuteClose);
    }

    public event EventHandler? RequestClose;

    public PatientDetailDto? PatientDetail
    {
        get => patientDetail;
        private set => SetProperty(ref patientDetail, value);
    }

    public ICommand CloseCommand { get; }

    public async Task LoadPatientProfileAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        using IDisposable busyHandle = busyState.Begin("Loading Master Patient Index (MPI) Profile…");
        try
        {
            PatientDetail = await patientApiClient.GetPatientByIdAsync(patientId, cancellationToken);
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }

    private void ExecuteClose()
    {
        RequestClose?.Invoke(this, EventArgs.Empty);
    }
}
