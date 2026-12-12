using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AutumnBox.GUI.Util.UI.Converters
{
    class VisibleIfNot : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var isTrue = parameter as bool? == true;
            var isNotNull = parameter != null;
            if (isNotNull || isTrue)
            {
                return false;
            }
            else
            {
                return false;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
