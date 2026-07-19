using System.Windows.Controls;
using Hospital.Desktop.Shell.ViewModels.Authentication;

namespace Hospital.Desktop.Shell.Views.Authentication;

public partial class ChangePasswordView : UserControl
{
    public ChangePasswordView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        CurrentPasswordBox.PasswordChanged -= OnPasswordChanged;
        NewPasswordBox.PasswordChanged -= OnPasswordChanged;
        ConfirmPasswordBox.PasswordChanged -= OnPasswordChanged;

        if (e.NewValue is ChangePasswordViewModel)
        {
            CurrentPasswordBox.PasswordChanged += OnPasswordChanged;
            NewPasswordBox.PasswordChanged += OnPasswordChanged;
            ConfirmPasswordBox.PasswordChanged += OnPasswordChanged;
        }
    }

    private void OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ChangePasswordViewModel vm)
        {
            vm.CurrentPassword = CurrentPasswordBox.Password;
            vm.NewPassword = NewPasswordBox.Password;
            vm.ConfirmPassword = ConfirmPasswordBox.Password;
        }
    }
}
