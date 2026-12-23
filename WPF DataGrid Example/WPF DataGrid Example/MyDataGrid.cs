using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Windows.Controls;

namespace WPF_DataGrid_Example
{
    public class MyDataGrid : DataGrid
    {

        public MyDataGrid() : base()
        {

            this.CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, new ExecutedRoutedEventHandler(MyExecutedRoutedEventHandler), new CanExecuteRoutedEventHandler(CanExecuteRoutedEventHandler)));

            this.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, new ExecutedRoutedEventHandler(MyExecutedRoutedEventHandler), new CanExecuteRoutedEventHandler(CanExecuteRoutedEventHandler)));

            this.CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, new ExecutedRoutedEventHandler(MyExecutedRoutedEventHandler), new CanExecuteRoutedEventHandler(CanExecuteRoutedEventHandler)));

        }

        private void MyExecutedRoutedEventHandler(object sender, ExecutedRoutedEventArgs e)
        {

            var i = e.Parameter;

        }



        private void CanExecuteRoutedEventHandler(object sender, CanExecuteRoutedEventArgs e)
        {

            e.CanExecute = true;

        }

    }

}
