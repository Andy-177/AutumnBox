using Avalonia.Input;
using AutumnBox.GUI.Views.Custom;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// MessageWindow 的交互逻辑
    /// </summary>
    public partial class MessageWindow : NiceWindow, INotifyPropertyChanged
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string MsgTitle
        {
            get => _title;
            set
            {
                _title = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _title;

        /// <summary>
        /// 信息
        /// </summary>
        public string Message
        {
            get => _message; set
            {
                _message = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _message;

        public MessageWindow()
        {
            InitializeComponent();
            DataContext = this;
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged([CallerMemberName]string caller = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(caller));
        }

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }
    }
}
