using System.Windows.Input;

namespace Hospital.Desktop.Shared.Mvvm;

/// <summary>
/// Synchronous ICommand implementation for simple navigation and UI commands.
/// For async operations use <see cref="AsyncRelayCommand"/>.
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool>? canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
        this.canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => execute();

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>
/// Generic synchronous ICommand implementation.
/// </summary>
public sealed class RelayCommand<T> : ICommand
{
    private readonly Action<T> execute;
    private readonly Predicate<T>? canExecute;

    public RelayCommand(Action<T> execute, Predicate<T>? canExecute = null)
    {
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
        this.canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        if (canExecute == null)
        {
            return true;
        }

        if (parameter is T val)
        {
            return canExecute(val);
        }

        return parameter == null && default(T) == null && canExecute(default!);
    }

    public void Execute(object? parameter)
    {
        if (parameter is T val)
        {
            execute(val);
        }
        else if (parameter == null && default(T) == null)
        {
            execute(default!);
        }
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
