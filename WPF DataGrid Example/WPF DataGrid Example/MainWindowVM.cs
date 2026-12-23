using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections;
using System.Windows.Threading;
using System.Reflection;
using System.Windows.Controls;
using Microsoft.Practices.Prism.Commands;
using System.Windows.Input;
//using WPF_DataGrid_Example;

namespace WPF_DataGrid_Example
{
    class MainWindowVM : DataGrid, INotifyPropertyChanged //: IRaiseItemChangedEvents
    {
        #region Commands
        public ICommand AddRowCommand { get; set; }
        public ICommand MouseDownCommand { get; set; }
        public ICommand SortCommand { get; set; }        
        #endregion
        #region Propreties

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

        private Decimal _idSum;
        public Decimal IdSum
        {
            get { return _idSum; }
            set { _idSum = value; NotifyPropertyChanged("IdSum"); }
        }

        private int countInTable;
        public int CountInTable
        {
            get { return countInTable; }
            set { countInTable = value; NotifyPropertyChanged("CountInTable"); RefreshStudentDatabase(); }
        }

        
        private int packageIndexCount;
        public int PackageIndexCount
        {
            get { return packageIndexCount; }
            set { packageIndexCount = value; NotifyPropertyChanged("PackageIndexCount"); }
        }

        public Collection DataGridItem { get; set; }
        private Collection selectedItem;

        public Collection SelectedItem
        {
            get { return selectedItem; }
            set { selectedItem = value; NotifyPropertyChanged("SelectedItem"); }
        }

        #endregion

        private ObservableCollection<Collection> student;

        public ObservableCollection<Collection> Student
        {
            get { return student; }
            set { student = value; NotifyPropertyChanged("Student");}
        }       

        public MainWindowVM()
        {
            Student = new ObservableCollection<Collection>();
            Student.CollectionChanged += (s, e) =>
            {
                NotifyPropertyChanged("Student");
            };
            //Commands
            AddRowCommand = new DelegateCommand<Collection>(CopyDimesionGridRow, CanCopyDimesionGridRow);
            MouseDownCommand = new DelegateCommand<Collection>(SortDataGridGroup, CanSortDataGridGroup);
            SortCommand = new DelegateCommand(OnDataGridSort);

            //this.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, new ExecutedRoutedEventHandler(CopyDimesionGridRowRoutedEventHandler), new CanExecuteRoutedEventHandler(CanCopyDimesionGridRowRoutedEventHandler)));
            OnActivated();
        }

        //public Action<Collection> CopyDimesionGridRow { new Collection(); }

        
        
        private void OnActivated()
        {
            RefreshStudentDatabase();
        }

        private void RefreshStudentDatabase()
        {
            if (CountInTable >= 0)
            {
                Student.Clear();
            }
            var count = CountInTable;
            if (countInTable != 0)
            {
                for (int i = 0; i < count; i++)
                {
                    if (i <= 3)
                    {
                        if (i == 0)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 0;
                            DataGridItem.StudentName = "Arun Kumar";
                            DataGridItem.Cource = "B.Tech";
                            DataGridItem.Address = "Punchshial_0";
                            Student.Add(DataGridItem);
                        }
                        else if (i == 1)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 1;
                            DataGridItem.StudentName = "Satendra Singh";
                            DataGridItem.Cource = "MCA";
                            DataGridItem.Address = "Crossing_5";
                            Student.Add(DataGridItem);
                        }
                        if (i == 2)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 10;
                            DataGridItem.StudentName = "Bijendra";
                            DataGridItem.Cource = "Accounts";
                            DataGridItem.Address = "Arjun coloney";
                            Student.Add(DataGridItem);
                        }
                        if (i == 3)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 3;
                            DataGridItem.StudentName = "Arun Kumar";
                            DataGridItem.Cource = "B.Tech";
                            DataGridItem.Address = "Punchshial_3";
                            Student.Add(DataGridItem);
                        }
                    }
                    else if (i <= 7)
                    {
                        if (i == 4)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 4;
                            DataGridItem.StudentName = "Satendra Singh";
                            DataGridItem.Cource = "MCA";
                            DataGridItem.Address = "Crossing_4";
                            Student.Add(DataGridItem);
                        }
                        if (i == 5)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 5;
                            DataGridItem.StudentName = "Arun Kumar";
                            DataGridItem.Cource = "B.Tech";
                            DataGridItem.Address = "Punchshial_1";
                            Student.Add(DataGridItem);
                        }
                        if (i == 6)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 6;
                            DataGridItem.StudentName = "Satendra Singh";
                            DataGridItem.Cource = "MCA";
                            DataGridItem.Address = "Crossing_6";
                            Student.Add(DataGridItem);
                        }
                        if (i == 7)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 7;
                            DataGridItem.StudentName = "Satendra Singh";
                            DataGridItem.Cource = "MCA";
                            DataGridItem.Address = "Crossing_7";
                            Student.Add(DataGridItem);
                        }
                    }
                    else if (i <= 11)
                    {
                        if (i == 8)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 8;
                            DataGridItem.StudentName = "Bijendra";
                            DataGridItem.Cource = "Accounts";
                            DataGridItem.Address = "Arjun coloney";
                            Student.Add(DataGridItem);
                        }
                        if (i == 9)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 9;
                            DataGridItem.StudentName = "Bijendra";
                            DataGridItem.Cource = "Accounts";
                            DataGridItem.Address = "Arjun coloney";
                            Student.Add(DataGridItem);
                        }
                        if (i == 10)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 2;
                            DataGridItem.StudentName = "Arun Kumar";
                            DataGridItem.Cource = "B.Tech";
                            DataGridItem.Address = "Punchshial_2";
                            Student.Add(DataGridItem);
                        }
                        if (i == 11)
                        {
                            DataGridItem = new Collection();
                            DataGridItem.ID = 11;
                            DataGridItem.StudentName = "Bijendra";
                            DataGridItem.Cource = "Accounts";
                            DataGridItem.Address = "Arjun coloney";
                            Student.Add(DataGridItem);
                        }
                    }
                }

                //Binding the Event "GridCollectionChanged" with each column.
                foreach (Collection c in Student)
                {
                    c.RaisGridCollectionChanged += new Collection.GridCollectionChanged(c_RaisGridCollectionChanged);
                }
            }

        }

        /// <summary> 
        /// Retrieves an object array to be passed as argument to BeginInvoke method
        /// </summary>
        /// <param name="labelMessage"></param>
        /// <param name="labelColor"></param>
        /// <returns></returns>
        /// 
        private void c_RaisGridCollectionChanged()
        {
            IdSum = Student.Sum(x => x.ID);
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
            }
        }

        #endregion


        private bool CanCopyDimesionGridRow(Collection obj)
        {
            if (obj!=null)
            {
                //TO DO: Add Validation Code Here To Validate weather row could be copied or not.
                return true;
            }
            return false;
        }

        private void CopyDimesionGridRow(Collection obj)
        {
            if (obj != null)
            {
                foreach (Collection item in Student)
                {

                }
                Student.Add(obj);
            }
         }

        private bool CanSortDataGridGroup(Collection obj)
        {
            if (obj != null)
            {
                //TO DO: Add Validation Code Here To Validate weather row could be copied or not.
                return true;
            }
            return false;
        }

        private void SortDataGridGroup(Collection obj)
        {
            if (obj != null)
            {

            }
        }
        private void OnDataGridSort()
        {
            if (Student != null)
            {
                //var studentList =
                //    Student.GroupBy(i => i.ID)
                //        .OrderBy(g => g.Min(i => i.StudentName))
                //    // and if you want to flatten the groupings back out
                //        .SelectMany(g => g);


                //var query = grades.GroupBy(student => student.Name)
                //  .Select(group =>
                //        new
                //        {
                //            Name = group.Key,
                //            Students = group.OrderByDescending(x => x.Grade)
                //        })
                //  .OrderBy(group => group.Students.First().Grade);



                AssignCollection(Student);
            }
        }

        string order = "ASC";
        private void AssignCollection(ObservableCollection<Collection> Student)
        {
            var collection = new ObservableCollection<Collection>();
            collection.AddRange(Student);
            Student.Clear();

            if (order == "ASC")
            {
                var studentGroups = collection.GroupBy(x => x.StudentName).OrderBy(x => x.Key).ToList();
                foreach (var item in studentGroups)
                {
                    var studentList = collection.Where(x => x.StudentName == item.Key).OrderBy(x => x.ID);
                    Student.AddRange(studentList);
                }
                order = "DES";
            }
            else if (order == "DES")
            {
                var studentGroups = collection.GroupBy(x => x.StudentName).OrderByDescending(x => x.Key).ToList();
                foreach (var item in studentGroups)
                {
                    var studentList = collection.Where(x => x.StudentName == item.Key).OrderBy(x => x.ID);
                    Student.AddRange(studentList);
                }
                order = "ASC";
            }
            //---------------------------To print only---------------------
            Console.WriteLine("-----------------------------------");
            foreach (var item1 in Student)
            {
                Console.WriteLine("{0}-{1}", item1.ID, item1.StudentName);
            }
            Console.WriteLine("-----------------------------------");
            //--------------------------------------------------------------
            collection.Clear();
        }
    }


    public static class CollectionExtensions
    {
        public static void AddRange<T>(this Collection<T> targetCollection, IEnumerable<T> collection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException("collection");
            }
            if (targetCollection == null)
            {
                throw new ArgumentNullException("targetCollection");
            }
            foreach (var item in collection)
            {
                targetCollection.Add(item);
            }
        }
    }
}
