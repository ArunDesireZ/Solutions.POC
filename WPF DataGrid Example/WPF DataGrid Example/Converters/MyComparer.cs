using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Markup;
using WPF_DataGrid_Example.Commands.Behaviours;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Controls;

namespace WPF_DataGrid_Example.Converters
{
    public class MyComparer : ICustomSorter
    {
        int i = 0;
        //public ListSortDirection  SortDirection { get; set; }

        private ListSortDirection sortDirection;

        public ListSortDirection SortDirection
        {
            get { return sortDirection; }
            set {
                    sortDirection = value; 
                    i = 0; 
                }
        }

        public int Compare(object x, object y)
        {
            //x==y 0
            //x<y  -ive
            //x>y  +ive
            i++;
            var obj1 = x as Collection;
            var obj2 = y as Collection;

            //// Ideally check for identical types/etc and IComparable here
            //PropertyInfo property = x.GetType().GetProperty(this.Field);
            //IComparable val1 = property.GetValue(x) as IComparable;
            //IComparable val2 = property.GetValue(y) as IComparable;

            int valueStudentName = obj1.StudentName.CompareTo(obj2.StudentName);
            int valueID = obj1.ID.CompareTo(obj2.ID);



            if (SortDirection == ListSortDirection.Ascending)
            {
                Console.WriteLine("{0}-{1}-{2}-{3}", valueStudentName, i, obj1.StudentName, obj1.ID);
                if (valueStudentName != 0)
                {
                    return valueStudentName;
                }
                else
                {
                    return valueID;
                }
            }
            else
            {
                Console.WriteLine("{0}-{1}-{2}-{3}", valueStudentName, i, obj1.StudentName, obj1.ID);
                if (valueStudentName != 0)
                {
                    return valueStudentName * -1;
                }
                else
                {
                    return valueID;
                }
            }
        }
    }

    //public abstract class BaseConverter : MarkupExtension
    //{
    //    public override object ProvideValue(IServiceProvider serviceProvider)
    //    {
    //        return this;
    //    }
    //}


    //public class MyComparer : BaseConverter, IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        return value.ToString();
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        return value.ToString();
    //    }
    //}
}
