using System.Windows.Controls;
using Hospital.Desktop.Shell.ViewModels.Authentication;

namespace Hospital.Desktop.Shell.Views.Authentication;

public partial class ResetPasswordView : UserControl
{
    public ResetPasswordView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        NewPasswordBox.PasswordChanged -= OnPasswordChanged;
        ConfirmPasswordBox.PasswordChanged -= OnPasswordChanged;

        if (e.NewValue is ResetPasswordViewModel)
        {
            NewPasswordBox.PasswordChanged += OnPasswordChanged;
            ConfirmPasswordBox.PasswordChanged += OnPasswordChanged;
        }
    }

    private void OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ResetPasswordViewModel vm)
        {
            vm.NewPassword = NewPasswordBox.Password;
            vm.ConfirmPassword = ConfirmPasswordBox.Password;
        }
    }
}
