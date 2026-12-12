using AutumnBox.GUI.ViewModels;
using AutumnBox.GUI.Views.Custom;
using Avalonia.Controls;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// LeafWindow 的交互逻辑
    /// </summary>
    public partial class LeafWindow : NiceWindow
    {
        public LeafWindow()
        {
            InitializeComponent();
            (DataContext as VMLeafUI).View = this;
        }

        private void DetailsTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.Text != null)
            {
                textBox.CaretIndex = textBox.Text.Length;
            }
        }
    }
}
