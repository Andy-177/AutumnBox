using AutumnBox.GUI.Models;
using AutumnBox.GUI.MVVM;
using AutumnBox.GUI.Views.Custom;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// OpenSourceWindow 的交互逻辑
    /// </summary>
    public partial class OpenSourceWindow : NiceWindow
    {
        public OpenSourceWindow()
        {
            InitializeComponent();
            try
            {
                var uri = new Uri("avares://AutumnBox.GUI/Resources/Images/github.png");
                using var stream = AssetLoader.Open(uri);
                Icon = new WindowIcon(new Bitmap(stream));
            }
            catch { }
        }

        private void Project_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (sender is Control control
                && control.DataContext is OpenSourceProject project
                && DataContext is ViewModelBase viewModel
                && viewModel.OpenUrl.CanExecute(project.Url))
            {
                viewModel.OpenUrl.Execute(project.Url);
            }
        }
    }
}
