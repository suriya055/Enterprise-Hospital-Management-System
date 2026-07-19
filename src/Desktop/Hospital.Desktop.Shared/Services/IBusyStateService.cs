namespace Hospital.Desktop.Shared.Services;

public interface IBusyStateService
{
    event EventHandler? BusyStateChanged;

    bool IsBusy { get; }

    string Message { get; }

    IDisposable Begin(string message);
}
