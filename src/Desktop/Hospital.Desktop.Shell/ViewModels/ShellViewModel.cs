using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels;

public sealed class ShellViewModel : ViewModelBase
{
    private readonly INavigationService navigationService;
    private readonly IBusyStateService busyStateService;
    private string currentLocation;
    private bool isBusy;
    private string busyMessage;

    public ShellViewModel(INavigationService navigationService, IBusyStateService busyStateService)
    {
        this.navigationService = navigationService;
        this.busyStateService = busyStateService;
        currentLocation = navigationService.CurrentLocation;
        busyMessage = string.Empty;
        navigationService.Navigated += HandleNavigated;
        busyStateService.BusyStateChanged += HandleBusyStateChanged;
    }

    public string ApplicationTitle => "Enterprise Hospital Management System";

    public string CurrentLocation
    {
        get => currentLocation;
        private set => SetProperty(ref currentLocation, value);
    }

    public bool IsBusy
    {
        get => isBusy;
        private set => SetProperty(ref isBusy, value);
    }

    public string BusyMessage
    {
        get => busyMessage;
        private set => SetProperty(ref busyMessage, value);
    }

    private void HandleNavigated(object? sender, EventArgs e)
    {
        CurrentLocation = navigationService.CurrentLocation;
    }

    private void HandleBusyStateChanged(object? sender, EventArgs e)
    {
        IsBusy = busyStateService.IsBusy;
        BusyMessage = busyStateService.Message;
    }
}
