using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;

namespace WPF_DataGrid_Example.Commands.Behaviours
{
    public class DataGridDataBindingBehavior : Behavior<DataGrid>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.TargetUpdated += AssociatedObject_TargetUpdated;
            AssociatedObject.LayoutUpdated += AssociatedObject_LayoutUpdated;
        }

        void AssociatedObject_LayoutUpdated(object sender, EventArgs e)
        {
            ClearBindingGroup();
        }

        private void AssociatedObject_TargetUpdated(object sender, System.Windows.Data.DataTransferEventArgs e)
        {
            ClearBindingGroup();
        }

        private void ClearBindingGroup()
        {
            if (this.AssociatedObject.Items == null) return;

            // Clear BindingGroup on already created rows
            foreach (var item in this.AssociatedObject.Items)
            {
                var row = AssociatedObject.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;
                if (row != null)
                {
                    row.BindingGroup = null;
                }
            }
        }
    }
}