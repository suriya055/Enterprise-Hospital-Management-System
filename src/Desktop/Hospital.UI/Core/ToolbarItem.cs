using System.Windows.Input;

namespace Hospital.UI.Core;

public class ToolbarItem
{
    public string Icon { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public ICommand? Command { get; set; }

    public object? CommandParameter { get; set; }

    public bool IsPrimary { get; set; }

    public bool IsVisible { get; set; } = true;

    public bool IsEnabled { get; set; } = true;

    public string Shortcut { get; set; } = string.Empty;

    public string ToolTip { get; set; } = string.Empty;
}
