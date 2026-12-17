using System.Globalization;

namespace SWT_project_advance_mobapp.Converters;

/// <summary>
/// Returns true when the bound string has text. Used to show or hide validation messages.
/// </summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => !string.IsNullOrWhiteSpace(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
