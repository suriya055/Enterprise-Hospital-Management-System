using System.Windows;
using System.Windows.Controls;

namespace Hospital.UI.Shell;

public partial class BrandArea : UserControl
{
    public static readonly DependencyProperty ApplicationNameProperty =
        DependencyProperty.Register(nameof(ApplicationName), typeof(string), typeof(BrandArea), new PropertyMetadata("Hospital Management System"));

    public static readonly DependencyProperty LogoIconProperty =
        DependencyProperty.Register(nameof(LogoIcon), typeof(string), typeof(BrandArea), new PropertyMetadata("🏥"));

    public static readonly DependencyProperty EnvironmentBadgeProperty =
        DependencyProperty.Register(nameof(EnvironmentBadge), typeof(string), typeof(BrandArea), new PropertyMetadata(string.Empty, OnEnvironmentBadgeChanged));

    public BrandArea()
    {
        InitializeComponent();
    }

    public string ApplicationName
    {
        get => (string)GetValue(ApplicationNameProperty);
        set => SetValue(ApplicationNameProperty, value);
    }

    public string LogoIcon
    {
        get => (string)GetValue(LogoIconProperty);
        set => SetValue(LogoIconProperty, value);
    }

    public string EnvironmentBadge
    {
        get => (string)GetValue(EnvironmentBadgeProperty);
        set => SetValue(EnvironmentBadgeProperty, value);
    }

    private static void OnEnvironmentBadgeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BrandArea control)
        {
            control.EnvironmentBadgeBorder.Visibility = string.IsNullOrWhiteSpace(e.NewValue as string)
                ? Visibility.Collapsed
                : Visibility.Visible;
        }
    }
}
