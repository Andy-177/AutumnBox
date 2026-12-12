using Avalonia.Controls;
using System.Collections.Generic;

namespace AutumnBox.GUI.Views.Custom
{
    /// <summary>
    /// 窗口令牌注册表:将业务令牌(如 LeafUI 的 Token、主窗口的 "mainv3")映射到实际窗口,
    /// 供对话框托管与通知定位目标窗口使用(替代 HandyControl 的 Dialog/Growl Token 机制)。
    /// </summary>
    public static class WindowTokenRegistry
    {
        private static readonly Dictionary<string, Window> windows = new Dictionary<string, Window>();

        public static void Register(string token, Window window)
        {
            if (string.IsNullOrEmpty(token) || window == null) return;
            windows[token] = window;
        }

        public static void Unregister(string token, Window window)
        {
            if (string.IsNullOrEmpty(token)) return;
            if (windows.TryGetValue(token, out var registered) && registered == window)
            {
                windows.Remove(token);
            }
        }

        public static Window? Get(string? token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            return windows.TryGetValue(token!, out var window) ? window : null;
        }
    }
}
