using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AutumnBox.GUI.Util.UI.Converters
{
    class ObjectEqualsToVisibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value?.Equals(parameter) ?? parameter == null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
