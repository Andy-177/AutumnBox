using Avalonia.Controls;

namespace AutumnBox.GUI.Util
{
    /// <summary>
    /// 应用资源读取助手。Avalonia 的 ResourceDictionary 索引器不搜索合并字典,
    /// 必须使用 TryGetResource 才能命中通过 ResourceInclude 合并进来的语言/主题字典
    /// (WPF 的索引器会搜索合并字典,迁移后需统一走此助手)。
    /// </summary>
    public static class AppResourceHelper
    {
        public static object? Get(object key)
        {
            return App.Current.Resources.TryGetResource(key, null, out var value) ? value : null;
        }

        public static string? GetString(object key)
        {
            return App.Current.Resources.TryGetResource(key, null, out var value) ? value?.ToString() : null;
        }
    }
}
