using Avalonia.Controls;
using Avalonia.Input;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// LoadingWindow 的交互逻辑
    /// </summary>
    public partial class LoadingWindow : Window
    {
        public LoadingWindow()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }
    }
}
