//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Windows.Controls.Primitives;

//namespace WPF_DataGrid_Example.Commands.Behaviours
//{
//    public class ButtonBaseClickCommandBehavior : CommandBehaviorBase<ButtonBase>
//    {
//        public ButtonBaseClickCommandBehavior(ButtonBase clickableObject) : base(clickableObject)
//        {
//            clickableObject.Click += OnClick;
//        }

//        private void OnClick(object sender, System.Windows.RoutedEventArgs e)
//        {
//            ExecuteCommand();
//        }
//    }
//}
