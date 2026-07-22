using System.Windows;
using System.Windows.Controls;

namespace Hospital.UI.Shell;

public partial class SettingsMenu : UserControl
{
    public SettingsMenu()
    {
        InitializeComponent();
    }

    private void OnSettingsButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.ContextMenu != null)
        {
            button.ContextMenu.IsOpen = true;
        }
    }
}
