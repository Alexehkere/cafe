using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace MyApp.Views
{
    public class StatusToBrushConverter : IValueConverter
    {
        public static readonly StatusToBrushConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string status)
                return Brushes.Gray;

            return status.Trim() switch
            {
                "New"       => new SolidColorBrush(Color.Parse("#FF9500")),   // Оранжевый
                "Accepted"  => new SolidColorBrush(Color.Parse("#007AFF")),   // Яркий синий (как в iOS)
                "Cooking"   => new SolidColorBrush(Color.Parse("#FF6B00")),   // Тёмно-оранжевый
                "Ready"     => new SolidColorBrush(Color.Parse("#FFCC00")),   // Жёлтый
                "Paid"      => new SolidColorBrush(Color.Parse("#58D68D")),   // ТВОЙ ЗЕЛЁНЫЙ
                _           => new SolidColorBrush(Color.Parse("#666666"))    // Серый
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}