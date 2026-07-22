using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hospital.Desktop.Shell.Controls;

public partial class StatusBadge : UserControl
{
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(StatusBadge), new PropertyMetadata(string.Empty, OnStatusChanged));

    public static readonly DependencyProperty StatusTypeProperty =
        DependencyProperty.Register(nameof(StatusType), typeof(string), typeof(StatusBadge), new PropertyMetadata("Info", OnStatusChanged));

    public StatusBadge()
    {
        InitializeComponent();
        ApplyTheme();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string StatusType
    {
        get => (string)GetValue(StatusTypeProperty);
        set => SetValue(StatusTypeProperty, value);
    }

    private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StatusBadge badge)
        {
            badge.ApplyTheme();
        }
    }

    private void ApplyTheme()
    {
        if (BadgeBorder == null || BadgeText == null)
        {
            return;
        }

        string status = (StatusType ?? Text ?? string.Empty).Trim().ToUpperInvariant();

        switch (status)
        {
            case "RELEASED":
                BadgeBorder.Background = (Brush)FindResource("BrushReleasedBg");
                BadgeText.Foreground = (Brush)FindResource("BrushReleasedForeground");
                break;

            case "PROCESSING":
            case "ANALYZING":
                BadgeBorder.Background = (Brush)FindResource("BrushProcessingBg");
                BadgeText.Foreground = (Brush)FindResource("BrushProcessingForeground");
                break;

            case "ACTIVE":
            case "SUCCESS":
            case "COMPLETED":
            case "VERIFIED":
            case "IN_STOCK":
                BadgeBorder.Background = (Brush)FindResource("BrushSuccessBg");
                BadgeText.Foreground = (Brush)FindResource("BrushSuccessForeground");
                break;

            case "COLLECTED":
            case "PENDING":
            case "WARNING":
            case "LOW_STOCK":
            case "IN_CONSULTATION":
            case "WAITING":
                BadgeBorder.Background = (Brush)FindResource("BrushPendingBg");
                BadgeText.Foreground = (Brush)FindResource("BrushPendingForeground");
                break;

            case "ERROR":
            case "CRITICAL":
            case "HIGH_RISK":
            case "DECEASED":
            case "CANCELLED":
            case "MERGED":
                BadgeBorder.Background = (Brush)FindResource("BrushCriticalBg");
                BadgeText.Foreground = (Brush)FindResource("BrushCriticalForeground");
                break;

            case "ORDERED":
            case "RECEIVED":
            case "REGISTERED":
            case "INFO":
            case "PRIMARY":
                BadgeBorder.Background = (Brush)FindResource("BrushInfoBg");
                BadgeText.Foreground = (Brush)FindResource("BrushInfoForeground");
                break;

            case "SCHEDULED":
                BadgeBorder.Background = (Brush)FindResource("BrushScheduledBg");
                BadgeText.Foreground = (Brush)FindResource("BrushScheduledForeground");
                break;

            default:
                BadgeBorder.Background = (Brush)FindResource("BrushInactiveBg");
                BadgeText.Foreground = (Brush)FindResource("BrushInactive");
                break;
        }
    }
}
