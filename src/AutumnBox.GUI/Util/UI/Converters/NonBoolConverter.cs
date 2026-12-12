using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AutumnBox.GUI.Util.UI.Converters
{
    class NonBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is bool b ? !b : true;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is bool b ? !b : true;
        }
    }
}
