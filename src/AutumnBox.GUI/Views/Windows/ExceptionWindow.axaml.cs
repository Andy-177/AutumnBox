using AutumnBox.GUI.Util;
using AutumnBox.GUI.Views.Custom;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// ExceptionWindow 的交互逻辑
    /// </summary>
    public partial class ExceptionWindow : NiceWindow, INotifyPropertyChanged
    {
        public string MessageTitle
        {
            get => _msgTitle;
            set
            {
                _msgTitle = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _msgTitle;

        public string Sketch
        {
            get => sketch;
            set
            {
                sketch = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string sketch;

        public string ExceptionMessage
        {
            get => _exMsg;
            set
            {
                _exMsg = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _exMsg;

        public ExceptionWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void RaisePropertyChanged([CallerMemberName]string memeberName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(memeberName));
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _ = ClipboardHelper.SetTextAsync(ExceptionMessage);
        }
    }
}
