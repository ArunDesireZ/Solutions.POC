using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.Prism.Commands;
using WPF_DataGrid_Example.Properties;

namespace WPF_DataGrid_Example.Commands
{
    class DelegateCommand : DelegateCommandBase
    {

        private readonly Func<object, bool> _canExecute;
        private readonly Action<object> _execute;

        public event EventHandler CanExecuteChanged;

        //public DelegateCommand(Action<object> execute) : this(execute, null)
        //{

        //}

        //public DelegateCommand(Action<object> execute, Func<object, bool> canExecute)
        //{
        //    _execute = execute;
        //    _canExecute = canExecute;
        //}

        public override bool CanExecute(object parameter)
        {
            if (_canExecute == null)
            {
                return true;
            }

            return _canExecute(parameter);
        }

        public override void Execute(object parameter)
        {
            _execute(parameter);
        }

        public void RaiseCanExecuteChanged()
        {
            if (CanExecuteChanged != null)
            {
                CanExecuteChanged(this, EventArgs.Empty);
            }
        }
    }
}
