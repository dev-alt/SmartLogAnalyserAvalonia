using System.Globalization;
using Avalonia.Data.Converters;

namespace SmartLogAnalyserAvalonia.Converters;

public class BoolToExpandTextConverter : IValueConverter
{
    public static readonly BoolToExpandTextConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isExpanded)
        {
            return isExpanded ? "Collapse" : "Expand";
        }
        return "Expand";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Avalonia.Data.BindingOperations.DoNothing;
    }
}