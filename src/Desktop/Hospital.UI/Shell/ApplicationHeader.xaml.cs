using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Hospital.UI.Shell;

public partial class ApplicationHeader : UserControl
{
    public static readonly DependencyProperty ApplicationNameProperty =
        DependencyProperty.Register(nameof(ApplicationName), typeof(string), typeof(ApplicationHeader), new PropertyMetadata("Enterprise Hospital Management System"));

    public static readonly DependencyProperty EnvironmentBadgeProperty =
        DependencyProperty.Register(nameof(EnvironmentBadge), typeof(string), typeof(ApplicationHeader), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty CurrentUserNameProperty =
        DependencyProperty.Register(nameof(CurrentUserName), typeof(string), typeof(ApplicationHeader), new PropertyMetadata("Administrator"));

    public static readonly DependencyProperty CurrentUserRoleProperty =
        DependencyProperty.Register(nameof(CurrentUserRole), typeof(string), typeof(ApplicationHeader), new PropertyMetadata("SUPER_ADMIN"));

    public static readonly DependencyProperty NotificationCountProperty =
        DependencyProperty.Register(nameof(NotificationCount), typeof(string), typeof(ApplicationHeader), new PropertyMetadata("5"));

    public static readonly DependencyProperty ToggleSidebarCommandProperty =
        DependencyProperty.Register(nameof(ToggleSidebarCommand), typeof(ICommand), typeof(ApplicationHeader), new PropertyMetadata(null));

    public static readonly DependencyProperty GlobalSearchCommandProperty =
        DependencyProperty.Register(nameof(GlobalSearchCommand), typeof(ICommand), typeof(ApplicationHeader), new PropertyMetadata(null));

    public static readonly DependencyProperty LogoutCommandProperty =
        DependencyProperty.Register(nameof(LogoutCommand), typeof(ICommand), typeof(ApplicationHeader), new PropertyMetadata(null));

    public ApplicationHeader()
    {
        InitializeComponent();
    }

    public string ApplicationName
    {
        get => (string)GetValue(ApplicationNameProperty);
        set => SetValue(ApplicationNameProperty, value);
    }

    public string EnvironmentBadge
    {
        get => (string)GetValue(EnvironmentBadgeProperty);
        set => SetValue(EnvironmentBadgeProperty, value);
    }

    public string CurrentUserName
    {
        get => (string)GetValue(CurrentUserNameProperty);
        set => SetValue(CurrentUserNameProperty, value);
    }

    public string CurrentUserRole
    {
        get => (string)GetValue(CurrentUserRoleProperty);
        set => SetValue(CurrentUserRoleProperty, value);
    }

    public string NotificationCount
    {
        get => (string)GetValue(NotificationCountProperty);
        set => SetValue(NotificationCountProperty, value);
    }

    public ICommand ToggleSidebarCommand
    {
        get => (ICommand)GetValue(ToggleSidebarCommandProperty);
        set => SetValue(ToggleSidebarCommandProperty, value);
    }

    public ICommand GlobalSearchCommand
    {
        get => (ICommand)GetValue(GlobalSearchCommandProperty);
        set => SetValue(GlobalSearchCommandProperty, value);
    }

    public ICommand LogoutCommand
    {
        get => (ICommand)GetValue(LogoutCommandProperty);
        set => SetValue(LogoutCommandProperty, value);
    }
}
