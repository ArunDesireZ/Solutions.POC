using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPF_DataGrid_Example
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isgroupsExpanded;

        public bool IsExpanded
        {
            get { return _isgroupsExpanded; }
            set
            {
                _isgroupsExpanded = value;
               // NotifyPropertyChanged("IsExpanded");
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowVM();
        }

        //private void Grid_GotMouseCapture(object sender, MouseEventArgs e)GotFocus
        //{

        //}

        #region  Window Title Code

        //protected override void OnInitialized(EventArgs e)
        //{
        //    WindowStartupLocation = WindowStartupLocation.CenterScreen;
        //    WindowStyle = WindowStyle.None;
        //    base.OnInitialized(e);
        //}

        //private void HandleMinimizeClick(Object sender, RoutedEventArgs e)
        //{
        //    WindowState = WindowState.Minimized;
        //}


        //private void HandleRestoreClick(Object sender, RoutedEventArgs e)
        //{

        //    if (WindowState == WindowState.Normal)
        //    {
        //        WindowState = WindowState.Maximized;
        //    }
        //    else
        //    {
        //        WindowState = WindowState.Normal;
        //    }
        //}


        #endregion
    }
}
