using System;
using System.Collections.Generic;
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
using DAL_Core;

namespace GntCore.Clients.User_Controle
{
    /// <summary>
    /// Interaction logic for ucClientInformations.xaml
    /// </summary>
    public partial class ucClientInformations : UserControl
    {
        int _ClientID = -1;

        public int ClientID
        {
            get { return _ClientID; }
            private set { _ClientID = value; }
        }


        public clsClient CurrentClient
        {
            get
            {
                return _CurrentClient;
            }
            
        }

        public clsPerosn CurrentPerson
        {
            get
            {

                return CurrentClient.PersonInformations;
            }
        }


        public string CommercialNumber { get; private set; }

        public string  Region { get;private set; }

        public double Debts { get; private set; }
        public double Sold { get; private set; }

        public short Rate { get; private set; }



        clsClient _CurrentClient {  get; set; }

        public ucClientInformations()
        {
            InitializeComponent();
            this.DataContext = this;    
        }


        private void _LoadClientData()
        {
            if (_ClientID == -1)
            {
                MessageBox.Show($"There is no Client exists with ID {_ClientID}", "Invalid data", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _CurrentClient = clsClient.Find(_ClientID);

            if (_CurrentClient == null) {

                MessageBox.Show($"There is no Client exists with ID {_ClientID} " , "Invalid data", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        

            ClientID = _CurrentClient.ClientID; 
            CommercialNumber = _CurrentClient.CommercialNumber;

            var CityAndWilaya = clsCity.GetWilayaAndCityNamesByCityID(_CurrentClient.CityID);

            Region = "Wilaya: " +CityAndWilaya.Item1 + $", Cilty: {CityAndWilaya.Item2}";
            Debts = _CurrentClient.Debt; 
            Sold = _CurrentClient.Sold;
            Rate = _CurrentClient.Rate;


        }

        public void LoadData(int ClientID)
        {
            this.ClientID = ClientID;
            _LoadClientData();

        }

    }
}
