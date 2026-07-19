using System.Windows.Controls;
using Hospital.Desktop.Shell.ViewModels.Authentication;

namespace Hospital.Desktop.Shell.Views.Authentication;

/// <summary>
/// Code-behind for LoginView.
/// Handles PasswordBox binding (WPF PasswordBox does not expose a bindable Password property
/// for security reasons — we push the value to the ViewModel imperatively).
/// </summary>
public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is LoginViewModel old)
        {
            PasswordBox.PasswordChanged -= OnPasswordChanged;
            _ = old;
        }

        if (e.NewValue is LoginViewModel)
        {
            PasswordBox.PasswordChanged += OnPasswordChanged;
        }
    }

    private void OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = PasswordBox.Password;
        }
    }
}
