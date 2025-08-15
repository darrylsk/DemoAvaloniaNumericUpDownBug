using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace DemoAvaloniaNumericUpDownBug.Converters;

// Bridges int <-> decimal (and decimal?) for NumericUpDown without using strings.
public sealed class IntToDecimalConverter : IValueConverter
{
    public static readonly IntToDecimalConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Source (VM) -> Target (NumericUpDown.Value: decimal?)
        if (value is int i) return (decimal)i;
        if (value is null) return (decimal)0;
        return BindingOperations.DoNothing;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Target (NumericUpDown.Value: decimal?) -> Source (VM int)
        if (value is null) return 0;

        if (value is decimal dec) return (int)dec;
        if (value is double dbl) return (int)dbl; // defensive: some paths use double
        if (value is float fl) return (int)fl;

        if (value is string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            if (decimal.TryParse(s, NumberStyles.Number, culture, out var d))
                return (int)d;
            return BindingOperations.DoNothing;
        }

        return BindingOperations.DoNothing;
    }
}

