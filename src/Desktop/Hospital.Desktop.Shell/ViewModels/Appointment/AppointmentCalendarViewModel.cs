using System.Collections.ObjectModel;
using Hospital.Application.Appointment.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Appointment;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Appointment;

public sealed class AppointmentCalendarViewModel : ViewModelBase
{
    private readonly IAppointmentApiClient appointmentClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private DateTime selectedDate = DateTime.Today;
    private AppointmentDto? selectedAppointment;

    public AppointmentCalendarViewModel(IAppointmentApiClient appointmentClient, IBusyStateService busyState)
    {
        this.appointmentClient = appointmentClient;
        this.busyState = busyState;

        Appointments = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<AppointmentDto> Appointments { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public DateTime SelectedDate
    {
        get => selectedDate;
        set => SetProperty(ref selectedDate, value);
    }

    public AppointmentDto? SelectedAppointment
    {
        get => selectedAppointment;
        set => SetProperty(ref selectedAppointment, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading clinical appointment calendar…");
        try
        {
            PagedResult<AppointmentDto>? result = await appointmentClient.SearchAppointmentsAsync(1, 50, SearchFilter, cancellationToken);
            Appointments.Clear();
            if (result?.Items != null)
            {
                foreach (AppointmentDto a in result.Items)
                {
                    Appointments.Add(a);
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
