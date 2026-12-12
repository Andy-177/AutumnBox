using AutumnBox.Leafx.Container;
using AutumnBox.Leafx.Enhancement.ClassTextKit;
using AutumnBox.OpenFramework;
using AutumnBox.OpenFramework.Extension;
using AutumnBox.OpenFramework.Extension.Leaf;
using AutumnBox.OpenFramework.Management;
using AutumnBox.OpenFramework.Open;
using AutumnBox.OpenFramework.Open.LKit;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace AutumnBox.Essentials.Extensions
{
    [ExtHidden]
    [ExtName("Install extension", "zh-cn:安装拓展模块")]
    [ClassText("title", "Select extension files (.dll / .zip)", "zh-cn:选择拓展模块文件 (.dll / .zip)")]
    [ClassText("restart_confirm", "Extensions installed. Restart AutumnBox to take effect now?", "zh-cn:拓展模块已安装,是否立即重启秋之盒以生效?")]
    [ClassText("installed", "Installed: {0}", "zh-cn:已安装: {0}")]
    [ClassText("skipped", "Skipped (unsupported file type): {0}", "zh-cn:已跳过(不支持的文件类型): {0}")]
    [ClassText("failed", "Failed to install {0}: {1}", "zh-cn:安装失败 {0}: {1}")]
    class EExtensionInstaller : LeafExtensionBase
    {
        [LMain]
        public void EntryPoint(ILeafUI ui, IAppManager app)
        {
            using (ui)
            {
                ui.Show();
                var files = PickFiles(this.RxGetClassText("title"));
                if (files.Count == 0)
                {
                    ui.Shutdown();
                    return;
                }

                var store = BuildInfo.ExtensionStore;
                if (!store.Exists) store.Create();

                int installed = 0;
                int failed = 0;
                foreach (var path in files)
                {
                    try
                    {
                        var ext = Path.GetExtension(path).ToLowerInvariant();
                        if (ext == ".dll")
                        {
                            InstallDll(path, store);
                            installed++;
                            ui.Println(string.Format(this.RxGetClassText("installed"), Path.GetFileName(path)));
                        }
                        else if (ext == ".zip")
                        {
                            installed += InstallZip(path, store, ui);
                        }
                        else
                        {
                            failed++;
                            ui.Println(string.Format(this.RxGetClassText("skipped"), path));
                        }
                    }
                    catch (Exception e)
                    {
                        failed++;
                        ui.Println(string.Format(this.RxGetClassText("failed"), path, e.Message));
                    }
                }

                if (installed > 0)
                {
                    try { OpenFx.RefreshExtensionsList(); } catch { }
                    app.RefreshExtensionView();
                    if (ui.DoYN(this.RxGetClassText("restart_confirm")))
                    {
                        app.RestartApp();
                        return;
                    }
                }
                ui.Finish(installed > 0 ? StatusMessages.Success : StatusMessages.Failed);
            }
        }

        private void InstallDll(string sourcePath, DirectoryInfo store)
        {
            string fileName = Path.GetFileName(sourcePath);
            string target = Path.Combine(store.FullName, fileName);
            if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(sourcePath, target, true);
            }
            CopySibling(sourcePath, store, fileName, ".pdb");
            CopySibling(sourcePath, store, fileName, ".deps.json");
        }

        private void CopySibling(string sourcePath, DirectoryInfo store, string fileName, string extension)
        {
            string sourceName = Path.GetFileNameWithoutExtension(fileName) + extension;
            string sibling = Path.Combine(Path.GetDirectoryName(sourcePath), sourceName);
            if (File.Exists(sibling))
            {
                File.Copy(sibling, Path.Combine(store.FullName, sourceName), true);
            }
        }

        private int InstallZip(string zipPath, DirectoryInfo store, ILeafUI ui)
        {
            int count = 0;
            using var archive = ZipFile.OpenRead(zipPath);
            foreach (var entry in archive.Entries)
            {
                var ext = Path.GetExtension(entry.FullName).ToLowerInvariant();
                if (ext != ".dll" && ext != ".pdb" && ext != ".deps.json") continue;
                // 仅取文件名(扁平化),避免 zip 路径穿越
                string entryName = Path.GetFileName(entry.FullName);
                if (string.IsNullOrEmpty(entryName)) continue;
                entry.ExtractToFile(Path.Combine(store.FullName, entryName), true);
                if (ext == ".dll")
                {
                    count++;
                    ui.Println(string.Format(this.RxGetClassText("installed"), entryName));
                }
            }
            return count;
        }

        private static List<string> PickFiles(string title)
        {
            TopLevel topLevel = null;
            try
            {
                topLevel = LakeProvider.Lake.Get<IBaseApi>().GetMainWindow() as TopLevel;
            }
            catch { }
            if (topLevel == null) return new List<string>();

            var options = new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = true,
                FileTypeFilter = new List<FilePickerFileType>
                {
                    new FilePickerFileType("Extension module") { Patterns = new[] { "*.dll", "*.zip" } },
                    new FilePickerFileType("All files") { Patterns = new[] { "*.*" } }
                }
            };

            IReadOnlyList<IStorageFile> picked;
            if (Dispatcher.UIThread.CheckAccess())
            {
                var task = topLevel.StorageProvider.OpenFilePickerAsync(options);
                if (!task.IsCompleted)
                {
                    var frame = new DispatcherFrame();
                    task.ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false), TaskScheduler.Default);
                    Dispatcher.UIThread.PushFrame(frame);
                }
                picked = task.GetAwaiter().GetResult();
            }
            else
            {
                picked = Dispatcher.UIThread.InvokeAsync(() => topLevel.StorageProvider.OpenFilePickerAsync(options))
                    .GetAwaiter().GetResult();
            }
            return picked
                .Select(f => f.TryGetLocalPath())
                .Where(p => p != null)
                .Cast<string>()
                .ToList();
        }
    }
}
