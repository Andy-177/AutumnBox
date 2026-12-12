using System;
using System.Windows.Input;

namespace AutumnBox.GUI.MVVM
{
    class MVVMCommand : ICommand
    {
        private EventHandler? _canExecuteChanged;

        public event EventHandler CanExecuteChanged
        {
            add => _canExecuteChanged += value;
            remove => _canExecuteChanged -= value;
        }

        public void RaiseCanExecuteChanged()
        {
            _canExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        private readonly Action<object> impl;
        private readonly Func<object, bool> canExecute;
        public MVVMCommand(Action<object> impl) : this(impl, null)
        {
        }
        public MVVMCommand(Action<object> impl, Func<object, bool> canExecute)
        {
            this.impl = impl;
            this.canExecute = canExecute ?? (obj => true);
        }
        public bool CanExecute(object parameter)
        {
            return canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            impl(parameter);
        }
    }
}
