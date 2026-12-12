using AutumnBox.GUI.Services;
using AutumnBox.GUI.ViewModels;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AutumnBox.GUI.Views.Controls
{
    /// <summary>
    /// TabsViewer 的交互逻辑
    /// </summary>
    public partial class TabsViewer : UserControl
    {
        public TabsViewer()
        {
            InitializeComponent();
        }

        private void CloseTabButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button
                && button.DataContext is ITabController tabController
                && DataContext is VMMainTabs viewModel)
            {
                if (tabController.OnClosing())
                {
                    viewModel.Tabs.Remove(tabController);
                    tabController.OnClosed();
                }
            }
        }
    }
}
