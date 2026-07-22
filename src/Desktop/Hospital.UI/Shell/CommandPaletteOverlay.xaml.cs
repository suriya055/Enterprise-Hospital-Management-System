using System.Windows.Controls;

namespace Hospital.UI.Shell;

public partial class CommandPaletteOverlay : UserControl
{
    public CommandPaletteOverlay()
    {
        InitializeComponent();
        IsVisibleChanged += (s, e) =>
        {
            if ((bool)e.NewValue)
            {
                SearchBox.Focus();
            }
        };
    }
}
