using System.Windows;
using System.Windows.Controls;

namespace Hospital.UI.Shell;

public partial class NotificationMenu : UserControl
{
    public static readonly DependencyProperty BadgeCountProperty =
        DependencyProperty.Register(nameof(BadgeCount), typeof(string), typeof(NotificationMenu), new PropertyMetadata("5"));

    public NotificationMenu()
    {
        InitializeComponent();
    }

    public string BadgeCount
    {
        get => (string)GetValue(BadgeCountProperty);
        set => SetValue(BadgeCountProperty, value);
    }

    private void OnNotificationButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.ContextMenu != null)
        {
            button.ContextMenu.IsOpen = true;
        }
    }
}
