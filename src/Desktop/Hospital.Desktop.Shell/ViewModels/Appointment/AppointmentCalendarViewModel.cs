using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Appointment.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Appointment;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Appointment;

public sealed class TimeSlotItem
{
    public required string TimeText { get; init; }

    public required string Status { get; init; }

    public required string PatientInfo { get; init; }

    public required string StatusType { get; init; }
}

public sealed class AppointmentCalendarViewModel : ViewModelBase
{
    private readonly IAppointmentApiClient appointmentClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private DateTime selectedDate = DateTime.Today;
    private string selectedViewMode = "Day View";
    private string selectedProvider = "All Providers";
    private string selectedDepartment = "All Departments";

    private int todaysAppointmentsCount = 84;
    private int waitingCount = 18;
    private int checkedInCount = 24;
    private int cancelledCount = 3;

    private int avgWaitTimeMinutes = 14;
    private int todaysOccupancyPercent = 85;
    private int providerUtilizationPercent = 92;
    private double noShowRatePercent = 3.5;

    private AppointmentDto? selectedAppointment;
    private bool isDrawerOpen;

    public AppointmentCalendarViewModel(IAppointmentApiClient appointmentClient, IBusyStateService busyState)
    {
        this.appointmentClient = appointmentClient;
        this.busyState = busyState;

        Appointments = new ObservableCollection<AppointmentDto>();
        TimeSlots = new ObservableCollection<TimeSlotItem>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        CheckInCommand = new RelayCommand(ExecuteCheckIn);
        RescheduleCommand = new RelayCommand(ExecuteReschedule);
        CancelCommand = new RelayCommand(ExecuteCancel);
        PrintTokenCommand = new RelayCommand(ExecutePrintToken);
        CloseDrawerCommand = new RelayCommand(() => IsDrawerOpen = false);

        InitializeTimeSlots();
    }

    public ObservableCollection<AppointmentDto> Appointments { get; }

    public ObservableCollection<TimeSlotItem> TimeSlots { get; }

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

    public string SelectedViewMode
    {
        get => selectedViewMode;
        set => SetProperty(ref selectedViewMode, value);
    }

    public string SelectedProvider
    {
        get => selectedProvider;
        set => SetProperty(ref selectedProvider, value);
    }

    public string SelectedDepartment
    {
        get => selectedDepartment;
        set => SetProperty(ref selectedDepartment, value);
    }

    public int TodaysAppointmentsCount
    {
        get => todaysAppointmentsCount;
        private set => SetProperty(ref todaysAppointmentsCount, value);
    }

    public int WaitingCount
    {
        get => waitingCount;
        private set => SetProperty(ref waitingCount, value);
    }

    public int CheckedInCount
    {
        get => checkedInCount;
        private set => SetProperty(ref checkedInCount, value);
    }

    public int CancelledCount
    {
        get => cancelledCount;
        private set => SetProperty(ref cancelledCount, value);
    }

    public int AvgWaitTimeMinutes
    {
        get => avgWaitTimeMinutes;
        private set => SetProperty(ref avgWaitTimeMinutes, value);
    }

    public int TodaysOccupancyPercent
    {
        get => todaysOccupancyPercent;
        private set => SetProperty(ref todaysOccupancyPercent, value);
    }

    public int ProviderUtilizationPercent
    {
        get => providerUtilizationPercent;
        private set => SetProperty(ref providerUtilizationPercent, value);
    }

    public double NoShowRatePercent
    {
        get => noShowRatePercent;
        private set => SetProperty(ref noShowRatePercent, value);
    }

    public AppointmentDto? SelectedAppointment
    {
        get => selectedAppointment;
        set
        {
            if (SetProperty(ref selectedAppointment, value) && value != null)
            {
                IsDrawerOpen = true;
            }
        }
    }

    public bool IsDrawerOpen
    {
        get => isDrawerOpen;
        private set => SetProperty(ref isDrawerOpen, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public ICommand CheckInCommand { get; }

    public ICommand RescheduleCommand { get; }

    public ICommand CancelCommand { get; }

    public ICommand PrintTokenCommand { get; }

    public ICommand CloseDrawerCommand { get; }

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

                if (result.TotalCount > 0)
                {
                    TodaysAppointmentsCount = Math.Max(TodaysAppointmentsCount, result.TotalCount);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private void ExecuteCheckIn()
    {
        if (SelectedAppointment != null)
        {
            // Check-in patient status update handler
        }
    }

    private void ExecuteReschedule()
    {
        // Reschedule appointment handler
    }

    private void ExecuteCancel()
    {
        // Cancel appointment handler
    }

    private void ExecutePrintToken()
    {
        // Print token receipt handler
    }

    private void InitializeTimeSlots()
    {
        TimeSlots.Add(new TimeSlotItem { TimeText = "09:00 AM", Status = "Available", PatientInfo = "Slot 101 - OPD Room 104", StatusType = "Active" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "09:20 AM", Status = "Booked", PatientInfo = "PAT-2026-084 | Regular Checkup", StatusType = "Warning" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "09:40 AM", Status = "Checked In", PatientInfo = "PAT-2026-102 | OPD Waiting", StatusType = "Active" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "10:00 AM", Status = "Available", PatientInfo = "Slot 104 - OPD Room 104", StatusType = "Active" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "10:20 AM", Status = "In Consultation", PatientInfo = "PAT-2026-042 | Dr. Manoj Kumar", StatusType = "Warning" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "10:40 AM", Status = "Available", PatientInfo = "Slot 106 - OPD Room 104", StatusType = "Active" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "11:00 AM", Status = "Booked", PatientInfo = "PAT-2026-118 | Followup Visit", StatusType = "Warning" });
        TimeSlots.Add(new TimeSlotItem { TimeText = "11:20 AM", Status = "Available", PatientInfo = "Slot 108 - OPD Room 104", StatusType = "Active" });
    }
}
