using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.Globalization;
using System.IO;

namespace AutumnBox.GUI.Util.UI.Converters
{
    /// <summary>
    /// 将字节数组(扩展图标数据)转换为 Avalonia 窗口图标 WindowIcon,供 LeafWindow 的 Icon 绑定使用。
    /// 空数据返回 null(由 NiceWindow 默认图标兜底的场景不受影响,窗口图标为空时系统默认显示)。
    /// </summary>
    class ByteArrayToWindowIconConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is byte[] bytes && bytes.Length > 0)
            {
                try
                {
                    return new WindowIcon(new Bitmap(new MemoryStream(bytes)));
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
