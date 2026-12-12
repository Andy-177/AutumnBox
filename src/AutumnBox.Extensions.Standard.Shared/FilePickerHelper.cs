using AutumnBox.Leafx.Container;
using AutumnBox.OpenFramework.Management;
using AutumnBox.OpenFramework.Open;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutumnBox.CoreModules
{
    /// <summary>
    /// Avalonia 文件选择器助手(替代 Win32 OpenFileDialog):
    /// 从主窗口获取 StorageProvider 弹出系统文件选择对话框,同步阻塞返回所选文件的本地路径。
    /// 用户取消时返回空列表。已在 UI 线程时使用 DispatcherFrame 嵌套泵,后台线程时先封送到 UI 线程。
    /// </summary>
    public static class FilePickerHelper
    {
        public static List<string> PickFiles(string? title, bool allowMultiple, params (string Name, string[] Patterns)[] fileTypes)
        {
            var topLevel = GetTopLevel();
            if (topLevel == null) return new List<string>();
            var options = new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = allowMultiple,
                FileTypeFilter = fileTypes
                    .Select(t => new FilePickerFileType(t.Name) { Patterns = t.Patterns })
                    .ToList()
            };
            if (Dispatcher.UIThread.CheckAccess())
            {
                var task = topLevel.StorageProvider.OpenFilePickerAsync(options);
                if (!task.IsCompleted)
                {
                    var frame = new DispatcherFrame();
                    task.ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false), TaskScheduler.Default);
                    Dispatcher.UIThread.PushFrame(frame);
                }
                return ToPaths(task.GetAwaiter().GetResult());
            }
            var files = Dispatcher.UIThread.InvokeAsync(() => topLevel.StorageProvider.OpenFilePickerAsync(options))
                .GetAwaiter().GetResult();
            return ToPaths(files);
        }

        private static List<string> ToPaths(IReadOnlyList<IStorageFile> files)
        {
            return files
                .Select(f => f.TryGetLocalPath())
                .Where(p => p != null)
                .Cast<string>()
                .ToList();
        }

        private static TopLevel? GetTopLevel()
        {
            try
            {
                var api = LakeProvider.Lake.Get<IBaseApi>();
                return api?.GetMainWindow() as TopLevel;
            }
            catch
            {
                return null;
            }
        }
    }
}
