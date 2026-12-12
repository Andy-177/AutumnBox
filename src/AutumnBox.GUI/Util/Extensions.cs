/*************************************************
** auth： zsh2401@163.com
** date:  2018/4/18 21:06:37 (UTC +8:00)
** desc： ...
*************************************************/

using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.IO;

namespace AutumnBox.GUI.Util
{
    public static class Extensions
    {
        private static Bitmap? defaultExtensionIcon;

        public static Bitmap? ToExtensionIcon(this byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return DefaultExtensionIcon;
            }
            try
            {
                return new Bitmap(new MemoryStream(bytes));
            }
            catch
            {
                return DefaultExtensionIcon;
            }
        }

        private static Bitmap? DefaultExtensionIcon
        {
            get
            {
                if (defaultExtensionIcon == null)
                {
                    try
                    {
                        var uri = new Uri("avares://AutumnBox.GUI/Resources/Icons/Menu/icon.png");
                        using var stream = AssetLoader.Open(uri);
                        defaultExtensionIcon = new Bitmap(stream);
                    }
                    catch { }
                }
                return defaultExtensionIcon;
            }
        }
    }
}
