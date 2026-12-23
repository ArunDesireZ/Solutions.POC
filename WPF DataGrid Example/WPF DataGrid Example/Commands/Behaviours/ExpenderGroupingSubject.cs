using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WPF_DataGrid_Example.Commands.Behaviours
{
    class ExpenderGroupingSubject
    {
        private static String name = null;
        private static Object groupType = null;

        public ExpenderGroupingSubject() { }
        public static String Name
        {
            get { return name; }
            set { name = value; }
        }

        public static Object GroupType
        {
            get { return groupType; }
            set { groupType = value; }

        }

     }
    
}
