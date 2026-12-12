using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AutumnBox.GUI.Util.UI.Converters
{
    /// <summary>
    /// 将 bool 转换为 IsVisible 的 bool 值(VisibleIf_IsTrue 时原样,VisibleIf_IsFalse 时取反)。
    /// 返回 bool 以绑定到 Avalonia 控件的 IsVisible 属性。
    /// </summary>
    class BoolToVisibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var param = parameter as BoolToVisibilityConverterParameter?;
            if (param == null || param == BoolToVisibilityConverterParameter.VisibleIf_IsTrue)
            {
                return VisibilityIfIsTrue(value is true);
            }
            else
            {
                return VisibilityIfIsFalse(value is true);
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var param = parameter as BoolToVisibilityConverterParameter?;
            var isVisible = value is true;
            if (param == null || param == BoolToVisibilityConverterParameter.VisibleIf_IsTrue)
            {
                return isVisible;
            }
            else
            {
                return !isVisible;
            }
        }

        private bool VisibilityIfIsTrue(bool v)
        {
            return v;
        }
        private bool VisibilityIfIsFalse(bool v)
        {
            return !v;
        }
    }
}
