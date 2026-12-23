using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace WPF_DataGrid_Example.Commands.Behaviours
{
    public class SaveControlState
    {
        Dictionary<Collection, bool> expandStates = new Dictionary<Collection, bool>();

        public bool this[Collection key]
        {
            get
            {
                if (!expandStates.ContainsKey(key)) return false;
                return expandStates[key];
            }
            set
            {
                expandStates[key] = value;
            }
        }
    }
}
