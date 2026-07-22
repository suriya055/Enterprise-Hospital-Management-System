using System.Windows;
using System.Windows.Controls;
using Hospital.Desktop.Shell.ViewModels.Authentication;

namespace Hospital.Desktop.App.Windows;

public partial class LoginWindow : Window
{
    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    public LoginViewModel ViewModel { get; }

    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox pBox)
        {
            ViewModel.Password = pBox.Password;
        }
    }
}
