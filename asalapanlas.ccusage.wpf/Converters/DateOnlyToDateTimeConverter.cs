using System.Globalization;
using System.Windows.Data;

namespace Asalapanlas.CcUsage.Wpf.Converters;

/// <summary>Bridges DateOnly in the ViewModel and the DateTime? that WPF DatePicker uses. Default DateOnly maps to null (no date).</summary>
public sealed class DateOnlyToDateTimeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is DateOnly date && date != default ? date.ToDateTime(TimeOnly.MinValue) : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is DateTime date ? DateOnly.FromDateTime(date) : default(DateOnly);
}
