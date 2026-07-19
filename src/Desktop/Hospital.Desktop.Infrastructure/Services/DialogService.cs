using System.Windows;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Infrastructure.Services;

public sealed class DialogService : IDialogService
{
    public void ShowInformation(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ShowError(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
