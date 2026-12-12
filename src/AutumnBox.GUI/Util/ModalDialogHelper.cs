using Avalonia.Controls;
using Avalonia.Threading;
using System;
using System.Threading.Tasks;

namespace AutumnBox.GUI.Util
{
    /// <summary>
    /// 同步模态对话框助手:在 WPF 中 Window.ShowDialog 是阻塞式模态调用并自带嵌套消息泵,
    /// 而 Avalonia 的 ShowDialog 是异步的。本助手在已处于 UI 线程时使用 DispatcherFrame
    /// 嵌套泵模拟同步模态语义,在后台线程时先封送到 UI 线程,使既有的同步调用代码无需改签名。
    /// </summary>
    public static class ModalDialogHelper
    {
        public static object? ShowModal(Window window, Window? owner)
        {
            return ShowModal<object?>(window, owner);
        }

        public static TResult? ShowModal<TResult>(Window window, Window? owner)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                window.WindowStartupLocation = owner != null
                    ? WindowStartupLocation.CenterOwner
                    : WindowStartupLocation.CenterScreen;
                if (owner != null)
                {
                    var task = window.ShowDialog<TResult>(owner);
                    if (!task.IsCompleted)
                    {
                        PumpUntil(task);
                    }
                    return task.GetAwaiter().GetResult();
                }
                else
                {
                    var tcs = new TaskCompletionSource<TResult?>();
                    window.Closed += (s, e) => tcs.TrySetResult(default);
                    window.Show();
                    var task = tcs.Task;
                    if (!task.IsCompleted)
                    {
                        PumpUntil(task);
                    }
                    return task.GetAwaiter().GetResult();
                }
            }
            return Dispatcher.UIThread.Invoke(() => ShowModal<TResult>(window, owner));
        }

        private static void PumpUntil(Task task)
        {
            var frame = new DispatcherFrame();
            task.ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false), TaskScheduler.Default);
            Dispatcher.UIThread.PushFrame(frame);
        }
    }
}
