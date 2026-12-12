using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AutumnBox.GUI.Util.UI.Converters
{
    /// <summary>
    /// 将对象是否为 null 转换为 IsVisible 的 bool 值。
    /// </summary>
    class NullToVisibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (parameter is NullToVisibilityConverterParameter.VisibleIf_IsNull)
            {
                return VisibleIf_IsNull(value);
            }
            else
            {
                return VisibleIf_IsNotNull(value);
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var isVisible = value is true;
            if (parameter == null || parameter is NullToVisibilityConverterParameter.VisibleIf_IsNotNull)
            {
                return isVisible;
            }
            else
            {
                return !isVisible;
            }
        }

        private bool VisibleIf_IsNull(object? v)
        {
            return v == null;
        }
        private bool VisibleIf_IsNotNull(object? v)
        {
            return v != null;
        }
    }
}
