using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BL_Core;
using DTO_s;
using GntCore.Articles;
using GntCore.Transfert;
using MaterialDesignThemes.Wpf;

namespace GntCore.Delagtes
{
    /// <summary>
    /// Interaction logic for winManageDelegates.xaml
    /// </summary>
    public partial class winManageDelegates : Page, INotifyPropertyChanged
    {
        private ObservableCollection<clsDelegate> _delegates;
        private clsDelegate _selectedDelegate;
        private string _searchText;
        private string _statusMessage;
        private int _totalDelegates;

        public winManageDelegates()
        {
            InitializeComponent();
            DataContext = this;
            InitializeData();
        }

        #region Properties

        public ObservableCollection<clsDelegate> Delegates
        {
            get => _delegates;
            set
            {
                _delegates = value;
                OnPropertyChanged(nameof(Delegates));
                TotalDelegates = _delegates?.Count ?? 0;
            }
        }

        public clsDelegate SelectedDelegate
        {
            get => _selectedDelegate;
            set
            {
                _selectedDelegate = value;
                OnPropertyChanged(nameof(SelectedDelegate));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                // You can implement search logic here
            }
        }

     

        public int TotalDelegates
        {
            get => _totalDelegates;
            set
            {
                _totalDelegates = value;
                OnPropertyChanged(nameof(TotalDelegates));
            }
        }

        #endregion

        #region Event Handlers

        private void AddNewDelegate_Click(object sender, RoutedEventArgs e)
        {
            // Handle Add New Delegate
            // You can implement your logic here
          
        }

        private void UpdateDelegate_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to update.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Handle Update Delegate
            // You can implement your logic here
           
        }

        private void DeleteDelegate_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to delete.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete delegate '{SelectedDelegate.FullName}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Handle Delete Delegate
                // You can implement your logic here
               
            }
        }

        private void ShowDelegateInfo_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to view information.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Handle Show Delegate Information
            // You can implement your logic here
           
        }

        private void MakeTransfer_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to make transfer.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            winTransfertArticles Tr = new winTransfertArticles(SelectedDelegate.DelegateID);  
            Tr.Show();
           
        }

        private void ShowStockBalance_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to view stock balance.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

             StockBalance stock = new StockBalance(SelectedDelegate.DelegateID);
             stock.ShowDialog();




        }

        private void ShowBillsHistory_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDelegate == null)
            {
                MessageBox.Show("Please select a delegate to view bills history.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Handle Show Bills History
            // You can implement your logic here
           
        }

        private void RefreshData_Click(object sender, RoutedEventArgs e)
        {
            // Handle Refresh Data
            // You can implement your logic here
            InitializeData();
           
        }

        #endregion

        #region Methods

        private void InitializeData()
        {
            // Initialize with sample data or load from your data source
            // Replace this with your actual data loading logic
            Delegates = new ObservableCollection<clsDelegate>(clsDelegate.GetAllDelegates());

            // Sample data - replace with your actual data loading
           // LoadSampleData();

           
        }

        private void LoadSampleData()
        {
            // This is sample data - replace with your actual data loading logic
            
        }

     

        #endregion

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

   
}
