using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Asalapanlas.CcUsage.Wpf.Converters;

/// <summary>Maps true to Visible. Pass ConverterParameter=inverse to map true to Collapsed.</summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isTrue = value is true;
        var inverse = parameter is string s && string.Equals(s, "inverse", StringComparison.OrdinalIgnoreCase);
        return (isTrue != inverse) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
