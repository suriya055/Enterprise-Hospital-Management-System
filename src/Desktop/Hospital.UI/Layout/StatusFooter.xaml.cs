using System.Windows;
using System.Windows.Controls;

namespace Hospital.UI.Layout;

public partial class StatusFooter : UserControl
{
    public static readonly DependencyProperty CurrentUserNameProperty =
        DependencyProperty.Register(nameof(CurrentUserName), typeof(string), typeof(StatusFooter), new PropertyMetadata("Administrator"));

    public static readonly DependencyProperty CurrentUserRoleProperty =
        DependencyProperty.Register(nameof(CurrentUserRole), typeof(string), typeof(StatusFooter), new PropertyMetadata("SUPER_ADMIN"));

    public static readonly DependencyProperty CurrentDateTextProperty =
        DependencyProperty.Register(nameof(CurrentDateText), typeof(string), typeof(StatusFooter), new PropertyMetadata(DateTime.Now.ToString("dd MMM yyyy | hh:mm tt")));

    public static readonly DependencyProperty SystemVersionTextProperty =
        DependencyProperty.Register(nameof(SystemVersionText), typeof(string), typeof(StatusFooter), new PropertyMetadata("v2.0.0"));

    public static readonly DependencyProperty StatusMessageProperty =
        DependencyProperty.Register(nameof(StatusMessage), typeof(string), typeof(StatusFooter), new PropertyMetadata("System Ready"));

    public StatusFooter()
    {
        InitializeComponent();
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

    public string CurrentDateText
    {
        get => (string)GetValue(CurrentDateTextProperty);
        set => SetValue(CurrentDateTextProperty, value);
    }

    public string SystemVersionText
    {
        get => (string)GetValue(SystemVersionTextProperty);
        set => SetValue(SystemVersionTextProperty, value);
    }

    public string StatusMessage
    {
        get => (string)GetValue(StatusMessageProperty);
        set => SetValue(StatusMessageProperty, value);
    }
}
