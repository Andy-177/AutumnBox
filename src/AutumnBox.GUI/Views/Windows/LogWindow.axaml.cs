using AutumnBox.GUI.Util;
using AutumnBox.GUI.ViewModels;
using AutumnBox.Logging.Management;
using Avalonia.Controls;
using Avalonia.Input;
using System.Text;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// LogWindow 的交互逻辑
    /// </summary>
    public partial class LogWindow : Window
    {
        public LogWindow()
        {
            InitializeComponent();
            (DataContext as VMLog).Logs.CollectionChanged += Logs_CollectionChanged;

            KeyDown += LogWindow_KeyDown;
            LB.AddHandler(InputElement.PointerWheelChangedEvent, LB_PreviewMouseWheel, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        }

        private void Logs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SViewer.ScrollToEnd();
        }

        private void LogWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.C && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                CopySelected();
            }
        }

        private void CopySelected()
        {
            StringBuilder sb = new StringBuilder();
            foreach (ILog log in LB.SelectedItems)
            {
                sb.Append(log.ToFormatedString());
            }
            _ = ClipboardHelper.SetTextAsync(sb.ToString());
        }


        private void LB_PreviewMouseWheel(object sender, PointerWheelEventArgs e)
        {
            if (!e.Handled)
            {
                e.Handled = true;
                var offset = SViewer.Offset;
                SViewer.Offset = new Avalonia.Vector(offset.X, offset.Y - e.Delta.Y * 100);
            }
        }
    }
}
