using System.Globalization;

namespace Hw1;

public class RoundValueConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Округляем значение для отображения в Slider
        return Math.Round((double)value);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Округляем значение для обратной привязки к Stepper
        return Math.Round((double)value);
    }
}