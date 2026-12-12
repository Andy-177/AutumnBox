using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace AutumnBox.GUI.Views.Custom
{
    /// <summary>
    /// 秋之盒窗口基类:统一设置默认窗口图标(优先 icon.ico,不可用时回退到菜单图标 png),
    /// 并支持通过 HostToken 将当前窗口注册到 WindowTokenRegistry。
    /// </summary>
    public class NiceWindow : Window
    {
        public static readonly StyledProperty<string?> HostTokenProperty =
            AvaloniaProperty.Register<NiceWindow, string?>(nameof(HostToken));

        /// <summary>
        /// 本窗口的业务令牌(LeafUI token、主窗口 "mainv3" 等),用于对话框/通知定位
        /// </summary>
        public string? HostToken
        {
            get => GetValue(HostTokenProperty);
            set => SetValue(HostTokenProperty, value);
        }

        private static WindowIcon? defaultIcon;

        public NiceWindow()
        {
            Icon = DefaultIcon;
            Closed += (s, e) =>
            {
                if (HostToken != null)
                {
                    WindowTokenRegistry.Unregister(HostToken, this);
                }
            };
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == HostTokenProperty)
            {
                if (change.OldValue is string oldToken)
                {
                    WindowTokenRegistry.Unregister(oldToken, this);
                }
                if (change.NewValue is string newToken)
                {
                    WindowTokenRegistry.Register(newToken, this);
                }
            }
        }

        private static WindowIcon? DefaultIcon => defaultIcon ??= LoadDefaultIcon();

        private static WindowIcon? LoadDefaultIcon()
        {
            try
            {
                var uri = new Uri("avares://AutumnBox.GUI/Resources/Icons/icon.ico");
                if (AssetLoader.Exists(uri))
                {
                    using var stream = AssetLoader.Open(uri);
                    return new WindowIcon(new Bitmap(stream));
                }
            }
            catch { }
            try
            {
                var uri = new Uri("avares://AutumnBox.GUI/Resources/Icons/Menu/icon.png");
                if (AssetLoader.Exists(uri))
                {
                    using var stream = AssetLoader.Open(uri);
                    return new WindowIcon(new Bitmap(stream));
                }
            }
            catch { }
            return null;
        }
    }
}
