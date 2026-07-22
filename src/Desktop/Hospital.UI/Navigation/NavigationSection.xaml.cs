using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Hospital.UI.Navigation;

[ContentProperty(nameof(Content))]
public partial class NavigationSection : UserControl
{
    public static readonly DependencyProperty CategoryTitleProperty =
        DependencyProperty.Register(nameof(CategoryTitle), typeof(string), typeof(NavigationSection), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty CategoryIconProperty =
        DependencyProperty.Register(nameof(CategoryIcon), typeof(string), typeof(NavigationSection), new PropertyMetadata("📁"));

    public static readonly DependencyProperty IsExpandedProperty =
        DependencyProperty.Register(nameof(IsExpanded), typeof(bool), typeof(NavigationSection), new PropertyMetadata(true));

    public static new readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(object), typeof(NavigationSection), new PropertyMetadata(null));

    public NavigationSection()
    {
        InitializeComponent();
    }

    public string CategoryTitle
    {
        get => (string)GetValue(CategoryTitleProperty);
        set => SetValue(CategoryTitleProperty, value);
    }

    public string CategoryIcon
    {
        get => (string)GetValue(CategoryIconProperty);
        set => SetValue(CategoryIconProperty, value);
    }

    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public new object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }
}
