using AutumnBox.GUI.Views.Custom;
using AutumnBox.Leafx.Container.Support;
using Avalonia.Threading;
using System.Threading.Tasks;

namespace AutumnBox.GUI.Services.Impl
{
    [Component(Type = typeof(ISubWindowDialogManager))]
    class SubWindowDialogManagerImpl : ISubWindowDialogManager
    {
        public Task<object> ShowDialog(string token, ISubWindowDialog dialog)
        {
            var tcs = new TaskCompletionSource<object>();
            Dispatcher.UIThread.Post(async () =>
            {
                var owner = WindowTokenRegistry.Get(token) ?? App.Current.MainWindow;
                var window = new DialogWindow(dialog.View);
                object result = null;
                dialog.Finished += (s, e) =>
                {
                    result = e.Value;
                    window.Close();
                };
                window.Closed += (s, e) => tcs.TrySetResult(result);
                await window.ShowDialog(owner);
            });
            return tcs.Task;
        }
    }
}
