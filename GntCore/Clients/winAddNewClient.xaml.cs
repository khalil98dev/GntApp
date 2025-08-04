using System.Net.Http.Headers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.TextFormatting;
using BL_Core;
using GntCore.Global;
using GntCore.People;
using GntCore.People.UserControles;
using Microsoft.Win32.SafeHandles;

namespace GntCore.Clients
{
    /// <summary>
    /// Interaction logic for winAddNewClient.xaml
    /// </summary>
    public partial class winAddNewClient : Window
    {
        public Action OnClientManaged; 

        private void ClientManageHandler()
        {
            if(OnClientManaged!=null)
            {
                OnClientManaged?.Invoke();  
            }
        }
        public enum eMode { eAddNewClient = 0, eUpdateClient = 1 }

        public eMode Mode { get; set; }
        int _PersonID { get; set; }

        clsClient _Client { get; set; }

        public clsClient CurrentClient
        {
            get
            {
                return _Client;
            }

            set
            {
                _Client = value;
            }
        }

        private int _ClientID { get; set; }

        public int ClientID
        {
            get
            {
                return _ClientID;
            }

            set
            {
                _ClientID = value;
            }
        }


        List<string> _Wilayas { get; set; }

        // List<string> _Wilayas {  get; set; } 
        string _NationalNumber { get; set; }

        List<clsDelegate> _Delegates { get; set; }
        public winAddNewClient()
        {
            InitializeComponent();
            ucPersonInformationsCard.PersonChanged += OnPersonSelector;
            Mode = eMode.eAddNewClient;
            this.ClientID = -1;
            InitialiseDefaultData();


        }

        public winAddNewClient(int ClientID)
        {
            InitializeComponent();
            ucPersonInformationsCard.PersonChanged += OnPersonSelector;
            this.ClientID = ClientID;

            Mode = eMode.eUpdateClient;
            InitialiseDefaultData();

        }




        void _Search()
        {

            switch (cmbFilterSelector.Text)
            {
                case "Person ID":
                    try
                    {
                        int.TryParse(txtSearchPerson.Text.Trim(), out int PersonID);
                        ucPersonInformationsCard.LoadData(PersonID);
                        tbClientData.IsEnabled = true;
                    }
                    catch (Exception edd)
                    {
                        MessageBox.Show($"Error Message: {edd.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                    }
                    break;
                case "National Number":
                    try
                    {
                        ucPersonInformationsCard.LoadData(txtSearchPerson.Text.Trim().ToString());
                        tbClientData.IsEnabled = true;
                    }
                    catch (Exception edd)
                    {
                        MessageBox.Show($"Error Message: {edd.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    break;
                default:

                    return;

            }


        }


        private void _LoadDataToDelegateComboBox()
        {
            _Delegates = clsDelegate.GetAllDelegates();

            _Delegates.ForEach(D => cmbDelegateID.Items.Add(D.DelCode));
        }

        private void _LoadDataToRegionComboBox()
        {
            _Wilayas = clsCity.GetAllWilayas();
            _Wilayas.ForEach(i => { cmbRegion.Items.Add(i); });
        }



        void InitialiseDefaultData()
        {
            _LoadDataToDelegateComboBox();
            _LoadDataToRegionComboBox();

            switch (Mode)
            {
                case eMode.eUpdateClient:
                    CurrentClient = clsClient.Find(ClientID);

                    if (CurrentClient == null)
                    {
                        MessageBox.Show("This Client not available at present", "Not Found", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        this.Close();
                        return;
                    }

                    lblSelectedPerson.Text = CurrentClient.PersonID.ToString();
                    txtSearchPerson.Text = lblSelectedPerson.Text;
                    this._PersonID = CurrentClient.PersonID;
                    ucPersonInformationsCard.LoadData(_PersonID);
                    OnPersonSelector(this,new ucPersonCard.PersonArgs(ucPersonInformationsCard.PersonInformations.FullName, _PersonID));
                    ucPersonInformationsCard.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    txtSearchPerson.IsEnabled = false;
                    btnClear.IsEnabled = false;
                    txtClientID.Text = CurrentClient.CityID.ToString();
                    txtPersonID.Text = CurrentClient.PersonID.ToString();
                    //txt.Text = CurrentClient.PersonID.ToString();
                    txtCreatedByUserID.Text = (CurrentClient.CreatedByUserID == null || CurrentClient.CreatedByUserID == -1) ? "N/A" : CurrentClient.CreatedByUserID.ToString();
                    txtUpdatedByUserID.Text = (CurrentClient.UpdatedByUserID == null || CurrentClient.UpdatedByUserID == -1) ? "N/A" : CurrentClient.UpdatedByUserID.ToString();
                    cmbRegion.SelectedItem = clsCity.GetWilayaAndCityNamesByCityID(CurrentClient.CityID).Item1;
                    try
                    {
                        cmbDelegateID.SelectedItem = CurrentClient.DelegateInfo.DelCode;
                    }
                    catch(Exception e) { 
                    MessageBox.Show(@"Error when we trying to find delegate it may there is no delegate refrence to this 
                    Client yet" + $"{e.Message}" 
                        ,"Error",MessageBoxButton.OK,MessageBoxImage.Error);   
                    }
                    
                    break;
                case eMode.eAddNewClient:
                    ucPersonInformationsCard.IsEnabled = true;
                    btnSearch.IsEnabled = true;
                    txtSearchPerson.IsEnabled = true;
                    btnClear.IsEnabled = true;
                    ucPersonInformationsCard.Clear();   
                    break;

            }


            txtCreatedByUserID.Text = (clsGlobal.CurrentUser == null) ? "Not emplement" : clsGlobal.CurrentUser.UserID.ToString();

            this.DataContext = CurrentClient;

        }

        private void OnPersonSelector(object sender, ucPersonCard.PersonArgs e)
        {

            lblSelectedPerson.Text = e.FullName.Trim();
            this._PersonID = e.PersonID;
            tbClientData.IsEnabled = !(_PersonID == 0 || _PersonID == -1 || _PersonID == null);      
            txtPersonID.Text = _PersonID.ToString();

        }



        private void cmbFilterSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {



        }

        private void txtSearchPerson_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtSearchPerson_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (cmbFilterSelector.Text == "Person ID")
            {
                char inputChar = e.Text.FirstOrDefault();

                e.Handled = !char.IsDigit(inputChar) && !char.IsControl(inputChar);
            }

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearchPerson.Text = string.Empty;
            _PersonID = -1;
            ucPersonInformationsCard.Clear();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            _Search();
        }

        private void txtSearchPerson_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnSearch_Click(null, null);
                e.Handled = true; // optional: prevent "ding" sound
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (tbControle.SelectedIndex == 1)
            {
                if (_PersonID == -1 || _PersonID == null)
                {
                    MessageBox.Show("You Must select a valid person firstly", 
                        "Invalid Person Selected", MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    tbControle.SelectedIndex = 0;
                    tbClientData.IsEnabled = false;
                    return;

                }
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            CurrentClient = new clsClient();

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            
            CurrentClient.DelegateID = clsDelegate.GetDelegateIDByDelegateCode(cmbDelegateID.SelectedItem.ToString());
           
            CurrentClient.CityID = clsCity.GetCityIDBy(cmbRegion.SelectedItem.ToString().Split("-")[1].Trim());
           
            CurrentClient.IsActive =  chkIsActive.IsChecked == true;
           
            CurrentClient.PersonID = _PersonID;
            
            switch (Mode)
            {
                case eMode.eAddNewClient:
                    CurrentClient.CreatedByUserID = 63;
                    break;
                case eMode.eUpdateClient:
                    CurrentClient.UpdatedByUserID = 63;
                    break;

                    default:
                    return;
            }

            if (CurrentClient.Save())
            {
                switch(Mode)
                {
                    case eMode.eAddNewClient:
                        MessageBox.Show("Client Saved with Success", "Saved", MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        ClientManageHandler(); 
                        break;
                    case eMode.eUpdateClient:
                        MessageBox.Show("Client Updates with Success", "Updated", MessageBoxButton.OK,
                           MessageBoxImage.Information);
                        ClientManageHandler();
                        break; 
                    default:
                        return;
                }
            }else
            {
                MessageBox.Show("Client can't be proccess ", "Error", MessageBoxButton.OK,
                           MessageBoxImage.Error);
                return;
            }

        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            winAddUpdatePerson AddPerson = new winAddUpdatePerson();
            AddPerson.OnpersonAdded += PersonID =>
            {
                cmbFilterSelector.SelectedIndex = 0;
                txtSearchPerson.Text = PersonID.ToString();
                btnSearch_Click(null, null);
            };
            AddPerson.ShowDialog(); 


        }
    }
}
