using AutumnBox.GUI.ViewModels;
using Avalonia.Interactivity;
using Avalonia.Controls;
using Avalonia.Input;
using System;

namespace AutumnBox.GUI.Views.Windows
{
    /// <summary>
    /// InputWindow 的交互逻辑
    /// </summary>
    public partial class InputWindow : Window
    {
        private readonly string hint;
        public Func<string, bool> InputCheck
        {
            get
            {
                return (DataContext as VMInputWindow)?.InputCheck;
            }
            set
            {
                (DataContext as VMInputWindow).InputCheck = value;
            }
        }

        public string Hint
        {
            get
            {
                return (DataContext as VMInputWindow).Hint;
            }
            set
            {
                (DataContext as VMInputWindow).Hint = value;
            }
        }

        public string Result { get; private set; }

        public InputWindow(string hint, Func<string, bool> inputCheck = null)
        {
            InitializeComponent();
            Loaded += InputWindow_Loaded;
            this.hint = hint;
            this.InputCheck = inputCheck;
        }

        private void InputWindow_Loaded(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var vm = DataContext as VMInputWindow;
            vm.CloseAction = (result) =>
            {
                Result = result;
                Close(result != null);
            };
            vm.Hint = hint;
        }

        private void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }
    }
}
