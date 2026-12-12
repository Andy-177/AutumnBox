using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// YNWindow 的交互逻辑
    /// </summary>
    public partial class YNWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged([CallerMemberName]string caller = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(caller));
        }
        public string Message
        {
            get => _message; set
            {
                _message = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _message;

        public string BtnYES
        {
            get => _btnYES; set
            {
                _btnYES = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _btnYES;

        public string BtnNO
        {
            get => _btnNO; set
            {
                _btnNO = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _btnNO;
        public YNWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Button_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close(true);
        }

        private void Button_Click_1(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close(false);
        }

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }
    }
}
