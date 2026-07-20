using System.Globalization;
using System.Windows.Data;
using Hospital.Desktop.Infrastructure.Authorization;

namespace Hospital.Desktop.Shell.Behaviors;

/// <summary>
/// WPF ValueConverter checking if current user has the specified permission code parameter.
/// Returns Visibility.Visible if authorized, Visibility.Collapsed if unauthorized.
/// </summary>
public sealed class HasPermissionConverter : IValueConverter
{
    public static IPermissionGuard? PermissionGuard { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is string permissionCode && PermissionGuard is not null)
        {
            bool hasPermission = PermissionGuard.HasPermission(permissionCode);
            return hasPermission ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }

        return System.Windows.Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("HasPermissionConverter only supports one-way bindings.");
    }
}
