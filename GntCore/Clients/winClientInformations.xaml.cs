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
using System.Windows.Shapes;
using BL_Core;
using GntCore.People;

namespace GntCore.Clients
{
    /// <summary>
    /// Interaction logic for winClientInformations.xaml
    /// </summary>
    public partial class winClientInformations : Window
    {
        int _ClientID {  get; set; }

        public int ClientID { get
            { 
                return _ClientID;
            } 
            set
            { 
                _ClientID = value;             
            }
        
        }

        public clsClient CurrentClient { get; set; }    

        public clsPerosn CurrentPerson { get; set; }    



        public winClientInformations()
        {
            InitializeComponent();
        }

        public winClientInformations(int ClientID)
        {
            InitializeComponent();
            this.ClientID = ClientID;
            LoadData();

        }

        private void _LoadDataToClient()
        {
           ucClientData.LoadData(ClientID);
           CurrentClient = ucClientData.CurrentClient;
        }

        private void _LoadDataToPerson()
        {
            ucPersnData.LoadData(CurrentClient.PersonID);
            CurrentPerson = ucClientData.CurrentPerson;
        }


        public void LoadData()
        {
            if(ClientID==null || ClientID==-1)
            {
                MessageBox.Show($"Client Not Exists with ID {ClientID}", "Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);
                this.Close();
                return;
            }



            try
            {
                _LoadDataToClient();
            } catch (Exception ex) { 
            
                MessageBox.Show("Can't Load Data to Client User Controle, May be this Client are Deleted","Error",MessageBoxButton.OK,
                    MessageBoxImage.Error);
                this.Close ();
                return; 
            }

            try
            {
                _LoadDataToPerson();
            }catch(Exception ex)
            {

                MessageBox.Show("Can't Load Data to Person User Controle, May be this Person are Deleted", "Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);
                this.Close();
                return;
            }




        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
