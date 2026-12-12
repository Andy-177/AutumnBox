using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// ChoiceWindow 的交互逻辑
    /// </summary>
    public partial class ChoiceWindow : Window, INotifyPropertyChanged
    {
        public int ClickedBtn { get; private set; } = 0;
        public const int BTN_CANCEL = 0;
        public const int BTN_LEFT = 1;
        public const int BTN_RIGHT = 2;
        public string Message
        {
            get => _message; set
            {
                _message = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _message;

        public string BtnLeft
        {
            get => _btnLeft; set
            {
                _btnLeft = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _btnLeft;

        public string BtnRight
        {
            get => _btnRight; set
            {
                _btnRight = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _btnRight;

        public string BtnCancel
        {
            get => _btnCancel; set
            {
                _btnCancel = App.Current.Resources.TryGetResource(value, null, out var resource) ? resource?.ToString() ?? value : value;
                RaisePropertyChanged();
            }
        }
        private string _btnCancel;

        public ChoiceWindow()
        {
            InitializeComponent();
            BtnCancel = "ChoiceWindowBtnCancel";
            BtnLeft = "ChoiceWindowBtnNo";
            BtnRight = "ChoiceWindowBtnYes";
            DataContext = this;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged([CallerMemberName]string caller = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(caller));
        }

        private void Button_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ClickedBtn = BTN_CANCEL;
            Close();
        }

        private void Button_Click_1(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ClickedBtn = BTN_LEFT;
            Close();
        }

        private void Button_Click_2(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ClickedBtn = BTN_RIGHT;
            Close();
        }

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }
    }
}
