using Avalonia.Controls;
using Avalonia.Input;
using System.Threading.Tasks;

namespace AutumnBox.GUI.Util
{
    /// <summary>
    /// 剪贴板助手(替代 WPF 的静态 Clipboard.SetText):通过当前主窗口的 Avalonia 剪贴板写入文本。
    /// 内部吞没异常,调用方可安全地忽略返回的 Task。
    /// </summary>
    public static class ClipboardHelper
    {
        public static async Task SetTextAsync(string text)
        {
            try
            {
                var clipboard = (App.Current?.MainWindow as TopLevel)?.Clipboard;
                if (clipboard == null) return;
                var transfer = new DataTransfer();
                transfer.Add(DataTransferItem.CreateText(text));
                await clipboard.SetDataAsync(transfer);
            }
            catch { }
        }
    }
}
