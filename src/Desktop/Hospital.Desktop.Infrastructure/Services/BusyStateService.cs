using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Infrastructure.Services;

public sealed class BusyStateService : IBusyStateService
{
    private int busyCount;

    public event EventHandler? BusyStateChanged;

    public bool IsBusy => busyCount > 0;

    public string Message { get; private set; } = string.Empty;

    public IDisposable Begin(string message)
    {
        Interlocked.Increment(ref busyCount);
        Message = message;
        BusyStateChanged?.Invoke(this, EventArgs.Empty);
        return new BusyScope(this);
    }

    private void End()
    {
        if (Interlocked.Decrement(ref busyCount) <= 0)
        {
            busyCount = 0;
            Message = string.Empty;
        }

        BusyStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private sealed class BusyScope(BusyStateService owner) : IDisposable
    {
        private bool disposed;

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            owner.End();
        }
    }
}
