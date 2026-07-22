using System.Windows;
using System.Windows.Controls;

namespace Hospital.UI.Layout;

public partial class WorkspaceToolbar : UserControl
{
    public static readonly DependencyProperty ActionContentProperty =
        DependencyProperty.Register(nameof(ActionContent), typeof(object), typeof(WorkspaceToolbar), new PropertyMetadata(null));

    public static readonly DependencyProperty InfoContentProperty =
        DependencyProperty.Register(nameof(InfoContent), typeof(object), typeof(WorkspaceToolbar), new PropertyMetadata(null));

    public WorkspaceToolbar()
    {
        InitializeComponent();
    }

    public object ActionContent
    {
        get => GetValue(ActionContentProperty);
        set => SetValue(ActionContentProperty, value);
    }

    public object InfoContent
    {
        get => GetValue(InfoContentProperty);
        set => SetValue(InfoContentProperty, value);
    }
}
