using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using BL_Core;
using DTO_s;
using GntCore.Bill;
using GntCore.Clients;
namespace GntCore
{
    /// <summary>
    /// Interaction logic for ManageClients.xaml
    /// </summary>

    public partial class ManageClients : Page, INotifyPropertyChanged
    {

        

       
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
                     => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        ObservableCollection<clsClientDto.ClientRecordDto> _CurrentClients;
        public ObservableCollection<clsClientDto.ClientRecordDto> Clients
        {
            get
            {
                return _CurrentClients;
            }

            set
            {
                _CurrentClients = value;
                OnPropertyChanged(nameof(Clients));
            }
        }

        
        public ManageClients()
        {

            Clients = new ObservableCollection<clsClientDto.ClientRecordDto>();   
            InitializeComponent();
            LoadData();
            SetupDataGridClients();

        }

        private void LoadData()
        {
            this.DataContext = this;
            Clients = new ObservableCollection < clsClientDto.ClientRecordDto>(clsClient.ClientRecords());    
           
        }

        private void mnuShowInfo_Click(object sender, RoutedEventArgs e)
        {
           var SelectedClient = dgClients.SelectedItem as clsClientDto.ClientRecordDto;
            if (SelectedClient == null) { 
                MessageBox.Show("Selected Item is null","Nullable Data",MessageBoxButton.OK, MessageBoxImage.Error);    
                return; 
            
            }
            winClientInformations ClientData = new winClientInformations(SelectedClient.ClientID);
            ClientData.Show();


        }

        private void _ClearFilter()
        {
      
            txtFilterFullName.Text = string.Empty;

        }

      



        ICollectionView _ClientsView;
        

        void SetupDataGridClients()
        {
            _ClientsView = CollectionViewSource.GetDefaultView(_CurrentClients);
           // dgClients.ItemsSource = _ClientsView;   

        }

        private void FilterClients()
        {
            string searchText = txtFilterFullName.Text.ToLower()?? string.Empty;

            if (string.IsNullOrEmpty(searchText))
            {
                _ClientsView.Filter = null;
               
            }
            else
            {
                _ClientsView.Filter = item =>
                {
                    if (item is clsClientDto.ClientRecordDto client)
                    {
                        return client.City.ToLower().Contains(searchText) ||
                               client.FullName.ToLower().Contains(searchText) ||
                               client.Willaya.ToLower().Contains(searchText) || 
                               client.AllPhones.ToLower().Contains(searchText) || 
                               client.DelegateName.ToLower().Contains(searchText);
                    }
                    return false;
                };
                
            }


        }
        void _ApplyFilter()
        {
            FilterClients();
        }

        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            _ClearFilter();
        }

        private void txtFilterPhone_TextChanged(object sender, TextChangedEventArgs e)
        {
            _ApplyFilter();
        }

        private void mnuAddClient_Click(object sender, RoutedEventArgs e)
        {
            winAddNewClient AddNew = new winAddNewClient();
            AddNew.OnClientManaged += Resfresh;
            AddNew.ShowDialog();
        }


        private void Resfresh()
        {
        
            LoadData();
           
        }


        private void mnuEditClient_Click(object sender, RoutedEventArgs e)
        {          
            if( dgClients.SelectedItem is clsClientDto.ClientRecordDto SelectedClient)
            {
                winAddNewClient Update = new winAddNewClient(SelectedClient.ClientID);
                Update.OnClientManaged += Resfresh;
                Update.ShowDialog();
            }else
            {
                MessageBox.Show("Invalid Selkected Client", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void mnuSalesOverview_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is clsClientDto.ClientRecordDto SelectedClient)
            {
                var ReportView = new ReportMenue(SelectedClient.ClientID);
                ReportView.ShowDialog();
            }
        }
    }
}
