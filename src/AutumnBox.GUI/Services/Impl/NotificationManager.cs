using AutumnBox.GUI.Util;
using AutumnBox.GUI.Views.Custom;
using AutumnBox.Leafx.Container.Support;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AutumnBox.GUI.Services.Impl
{
    [Component(Type = typeof(INotificationManager))]
    sealed class NotificationManager : INotificationManager
    {
        private const int STATE_CHECK_INTERVAL = 300;

        public string Token { get; set; }

        private static readonly Dictionary<Window, WindowNotificationManager> managers = new Dictionary<Window, WindowNotificationManager>();

        private Task WaitForTokenLoaded()
        {
            return Task.Run(() =>
            {
                while (Token == null)
                {
                    Thread.Sleep(STATE_CHECK_INTERVAL);
                }
            });
        }

        private WindowNotificationManager? GetManager(bool global)
        {
            var window = global
                ? App.Current.MainWindow
                : WindowTokenRegistry.Get(Token) ?? App.Current.MainWindow;
            if (window == null) return null;
            if (!managers.TryGetValue(window, out var manager))
            {
                manager = new WindowNotificationManager(window);
                managers[window] = manager;
            }
            return manager;
        }

        private void Show(NotificationType type, string msg)
        {
            var global = Program.CliOptions.GlobalNotification;
            GetManager(global)?.Show(new Notification
            {
                Type = type,
                Message = msg,
                Expiration = TimeSpan.FromSeconds(4)
            });
        }

        public async void Info(string msg)
        {
            await WaitForTokenLoaded();
            Dispatcher.UIThread.Invoke(() => Show(NotificationType.Information, msg));
        }

        public async void Warn(string msg)
        {
            await WaitForTokenLoaded();
            Dispatcher.UIThread.Invoke(() => Show(NotificationType.Warning, msg));
        }

        public Task<bool> Ask(string msg)
        {
            return Task.Run(() =>
             {
                 WaitForTokenLoaded().GetAwaiter().GetResult();
                 bool result = false;
                 Dispatcher.UIThread.Invoke(() =>
                 {
                     var window = GetManager(Program.CliOptions.GlobalNotification) != null
                         ? (WindowTokenRegistry.Get(Token) ?? App.Current.MainWindow)
                         : App.Current.MainWindow;
                     result = UserMessageBox.Show(window, ParseMsg(msg), string.Empty, UserMessageBoxButtons.YesNo)
                         == UserMessageBoxResult.Yes;
                 });
                 return result;
             });
        }

        public async void Success(string msg)
        {
            await WaitForTokenLoaded();
            Dispatcher.UIThread.Invoke(() => Show(NotificationType.Success, ParseMsg(msg)));
        }

        private string ParseMsg(string msg)
        {
            return App.Current.Resources.TryGetResource(msg, null, out var value)
                ? value?.ToString() ?? msg
                : msg;
        }
    }
}
