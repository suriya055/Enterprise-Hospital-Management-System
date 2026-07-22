using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Hospital.UI.Shell;

public partial class UserMenu : UserControl
{
    public static readonly DependencyProperty UserNameProperty =
        DependencyProperty.Register(nameof(UserName), typeof(string), typeof(UserMenu), new PropertyMetadata("Administrator"));

    public static readonly DependencyProperty UserRoleProperty =
        DependencyProperty.Register(nameof(UserRole), typeof(string), typeof(UserMenu), new PropertyMetadata("SUPER_ADMIN"));

    public static readonly DependencyProperty LogoutCommandProperty =
        DependencyProperty.Register(nameof(LogoutCommand), typeof(ICommand), typeof(UserMenu), new PropertyMetadata(null));

    public UserMenu()
    {
        InitializeComponent();
    }

    public string UserName
    {
        get => (string)GetValue(UserNameProperty);
        set => SetValue(UserNameProperty, value);
    }

    public string UserRole
    {
        get => (string)GetValue(UserRoleProperty);
        set => SetValue(UserRoleProperty, value);
    }

    public ICommand LogoutCommand
    {
        get => (ICommand)GetValue(LogoutCommandProperty);
        set => SetValue(LogoutCommandProperty, value);
    }

    private void OnUserButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.ContextMenu != null)
        {
            button.ContextMenu.IsOpen = true;
        }
    }
}
