using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NexusTrainer.Helpers;

/// <summary>
/// bool -> Visibility (true = Visible).
/// </summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool b = value is bool v && v;
        if (parameter is string s && s == "inv") b = !b;
        return b ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is Visibility vis && vis == Visibility.Visible;
}

/// <summary>
/// null -> Collapsed, иначе Visible.
/// </summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is null ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Сравнение значения с параметром ConverterParameter -> bool.
/// Используется для выделения активной навигационной вкладки.
/// </summary>
public sealed class EqualityToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null || parameter is null) return false;
        return value.ToString()?.Equals(parameter.ToString(), StringComparison.OrdinalIgnoreCase) ?? false;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// value.ToString() == parameter -> "active", иначе "inactive".
/// Удобно для триггера по Tag.
/// </summary>
public sealed class EqualityToActiveConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null || parameter is null) return "inactive";
        return value.ToString()?.Equals(parameter.ToString(), StringComparison.OrdinalIgnoreCase) == true
            ? "active" : "inactive";
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Возвращает одну из двух Brush по bool-значению.
/// ConverterParameter формата "#FF00D4FF|#FF7A7A9A"
/// </summary>
public sealed class BoolToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool b = value is bool v && v;
        if (parameter is not string s) return DependencyProperty.UnsetValue;
        var parts = s.Split('|');
        if (parts.Length != 2) return DependencyProperty.UnsetValue;
        var conv = new BrushConverter();
        return conv.ConvertFromString(b ? parts[0] : parts[1])!;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Текстовое представление статуса (LogLevel/CheatStatus и т.д.).
/// </summary>
public sealed class LogLevelToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var level = value?.ToString() ?? "Info";
        var color = level switch
        {
            "Success" => "#FF39FF14",
            "Warning" => "#FFFF6B35",
            "Error" => "#FFFF2D5F",
            "Info" => "#FF00D4FF",
            _ => "#FF7A7A9A"
        };
        var conv = new BrushConverter();
        return conv.ConvertFromString(color)!;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Форматирует long-адрес памяти как 0xHEX.
/// </summary>
public sealed class HexAddressConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is long l) return $"0x{l:X8}";
        if (value is ulong ul) return $"0x{ul:X8}";
        if (value is IntPtr p) return $"0x{p.ToInt64():X8}";
        return value?.ToString() ?? "—";
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
