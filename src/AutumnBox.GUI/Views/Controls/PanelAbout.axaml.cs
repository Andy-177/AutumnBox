using AutumnBox.GUI.MVVM;
using Avalonia.Controls;
using Avalonia.Input;

namespace AutumnBox.GUI.Views.Controls
{
    /// <summary>
    /// PanelAbout 的交互逻辑
    /// </summary>
    public partial class PanelAbout : UserControl
    {
        public PanelAbout()
        {
            InitializeComponent();
        }

        private void MailShield_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            ExecuteOpenUrl("mailto:zsh2401@163.com");
        }

        private void Website_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            ExecuteOpenUrl(GetResourceString("UrlOfficialWebsite"));
        }

        private void License_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            ExecuteShowWindowDialog("License");
        }

        private void OpenSource_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            ExecuteShowWindowDialog("OpenSource");
        }

        private void ExecuteOpenUrl(string url)
        {
            if (DataContext is ViewModelBase viewModel && viewModel.OpenUrl.CanExecute(url))
            {
                viewModel.OpenUrl.Execute(url);
            }
        }

        private void ExecuteShowWindowDialog(string windowName)
        {
            if (DataContext is ViewModelBase viewModel && viewModel.ShowWindowDialog.CanExecute(windowName))
            {
                viewModel.ShowWindowDialog.Execute(windowName);
            }
        }

        private static string GetResourceString(string key)
        {
            return App.Current.Resources.TryGetResource(key, null, out var value)
                ? value?.ToString() ?? key
                : key;
        }
    }
}
