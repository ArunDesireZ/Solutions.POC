using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using System.Collections;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows;

namespace WPF_DataGrid_Example
{
    public enum Days { Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday };
    public class Collection : INotifyPropertyChanged 
    {
        #region Properties        

        private bool _isgroupsExpanded;

        public bool IsExpanded
        {
            get { return _isgroupsExpanded; }
            set
            {
                _isgroupsExpanded = value;
                NotifyPropertyChanged("IsExpanded");
            }
        }

        private int packages;

        public int Packages
        {
            get { return packages; }
            set { packages = value; NotifyPropertyChanged("packages"); }               
        }
         

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; NotifyPropertyChanged("ID"); }
        }

        private string _studentName;

        public string StudentName
        {
            get { return _studentName; }
            set { _studentName = value; NotifyPropertyChanged("StudentName"); }
        }

        private string _cource;

        public string Cource
        {
            get { return _cource; }
            set { _cource = value; NotifyPropertyChanged("Cource"); }
        }

        private string _address;

        public string Address
        {
            get { return _address; }
            set { _address = value; NotifyPropertyChanged("Address"); }
        }

        private string _location;

        public string Location
        {
            get { return _location; }
            set { _location = value; NotifyPropertyChanged("Location"); }
        }

        #endregion
        public Collection() { }
        public Collection(int package, int _ID, string _studentName, string _cource, string _address, string _location)//, PropertyChangedEventHandler _PropertyChanged
        {
            Packages = package;
            ID = _ID;
            StudentName = _studentName;
            Cource = _cource;
            Address = _address;
            Location = _location;        
        }

        public delegate void GridCollectionChanged();
        public event GridCollectionChanged RaisGridCollectionChanged;

       
        //private void Collection_PropertyChanged(Object sender, EventArgs e)
        //{
        //    RaisGridCollectionChanged+=new Func<GridCollectionChanged>(Collection_RaisGridCollectionChanged);
        //} 

        public IDisposable Subscribe(IObserver<ArrayList> observer)
        {
            throw new NotImplementedException();
        }

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Private Helpers

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                RaisGridCollectionChanged();

            }
        }

        #endregion

        
    }
}
