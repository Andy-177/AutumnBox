using Avalonia.Controls;

namespace AutumnBox.GUI.Views.Custom
{
    /// <summary>
    /// 替代 HandyControl Dialog 的内容托管窗口:将任意 Avalonia 控件内容承载于
    /// 尺寸随内容自适应的窗口中,配合 ShowDialog(owner) 以模态方式显示。
    /// </summary>
    public class DialogWindow : NiceWindow
    {
        public DialogWindow()
        {
            InitializeWindow();
        }

        public DialogWindow(object? content)
        {
            InitializeWindow();
            Content = content;
        }

        private void InitializeWindow()
        {
            SizeToContent = SizeToContent.WidthAndHeight;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
    }
}
