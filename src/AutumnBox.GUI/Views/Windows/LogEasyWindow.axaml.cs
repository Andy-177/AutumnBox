using AutumnBox.GUI.Services;
using AutumnBox.GUI.Util;
using AutumnBox.Logging.Management;
using Avalonia.Controls;
using Avalonia.Threading;
using System.Collections.Generic;
using System.Linq;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// LogEasyWindow 的交互逻辑
    /// </summary>
    public partial class LogEasyWindow : Window
    {
        private readonly ILoggingManager logMg;
        public LogEasyWindow()
        {
            InitializeComponent();
            logMg = this.GetComponent<ILoggingManager>();
            logMg.Logs.All((log) =>
            {
                AppendLog(log.ToFormatedString() + "\n");
                return true;
            });
            ScrollToEnd();
            logMg.Logs.CollectionChanged += Logs_CollectionChanged;
        }

        private void AppendLog(string text)
        {
            logBox.Text += text;
        }

        private void ScrollToEnd()
        {
            if (logBox.Text != null)
            {
                logBox.CaretIndex = logBox.Text.Length;
            }
        }

        private void Logs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                foreach (ILog? item in e.NewItems)
                {
                    Dispatcher.UIThread.Post(() => AppendLog(item?.ToFormatedString() + "\n"));
                }
                Dispatcher.UIThread.Post(ScrollToEnd);
            }
        }
        protected override void OnClosing(WindowClosingEventArgs e)
        {
            base.OnClosing(e);
            logMg.Logs.CollectionChanged -= Logs_CollectionChanged;
        }
    }
}
