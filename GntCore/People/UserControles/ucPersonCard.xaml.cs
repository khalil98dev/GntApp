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
using DTO_s;
using static DTO_s.PersonRecordDto;

namespace GntCore.People.UserControles
{
    /// <summary>
    /// Interaction logic for ucPersonCard.xaml
    /// </summary>
    public partial class ucPersonCard : UserControl
    {

        public class PersonArgs : EventArgs
        {
            public string FullName { get; set; }

            public int PersonID { get; set; }

            public PersonArgs(string FullName,int PersonID) {
                this.FullName = FullName;   
                this.PersonID = PersonID;
            }
        }

        public event EventHandler<PersonArgs> PersonChanged;
        
        public void _OnPersonSelectHandler(string FullName,int PersonID)
        {
            if(PersonChanged!=null)
            {
                PersonChanged?.Invoke(this,new PersonArgs(FullName,PersonID));
            }
        }


        private int _PersonID;

        private List<string> _PhonesList; 


        public List<string> PhonesList
        {
            get
            {
                return _PhonesList; 
            }

            set
            {
                _PhonesList = value;
            }
        }

      
        private string _NationalNumber {get; set;}




        private PersonInfoDTO _PersonInfo;

        private clsPerosn _Person {  get; set; }    

        public clsPerosn PersonInformations 
        {
            get
            {
                return _Person;
            }

            set { 
                _Person = value;    
            }
        }



        public int PersonID
        {
            get
            {
                return _PersonID;
            }
            set { _PersonID = value; }
        }
        public ucPersonCard()
        {
            
            InitializeComponent();
            
        }

        private void _LoadDataToCard()
        {
            if(_PersonID == -1 || _PersonID == null)
            {
                MessageBox.Show($"Can't found the Person with ID {PersonID},Please try to select an other PersonID",
                    "Not Found",MessageBoxButton.OK,MessageBoxImage.Error);
                return; 
            }

            PersonInformations = clsPerosn.Find(PersonID);

            if (_Person == null) {

                MessageBox.Show($"Can't found the Person with ID {PersonID},Please try to select an other PersonID",
                   "Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
                
                return;
            }

            //Load Data To Card 
            _PersonInfo  = clsPerosn.PersonInformations(PersonID);

            if (_PersonInfo == null) {

                MessageBox.Show($"Can't load data,Person informations Error",
                      "Not Found", MessageBoxButton.OK, MessageBoxImage.Error);

                return;

            }

            PhonesList = clsPhone.GetPhoneListStringsByPersonID(PersonID);

            if (_PhonesList == null) { 
            MessageBox.Show("Can't Load Prson's Phones, May be this person has not any Phone related them or There is Error occured when tring to retrive Data, Click 'Edit' Button or call Develoepr",
                "Fail to Load",MessageBoxButton.OK,MessageBoxImage.Warning);    

            
            }else
            {

                PhoneNumbersList.Items.Clear();
                _PhonesList.ForEach(p => { PhoneNumbersList.Items.Add(p); });

                _OnPersonSelectHandler(_PersonInfo.FullName, _PersonInfo.PersonID);
            }
                


            this.DataContext = _PersonInfo;
        }

        private void _LoadDataToCardByNationalN()
        {
            if (_NationalNumber == string.Empty || _NationalNumber == null)
            {
                MessageBox.Show($"Can't found the Person with National Number {_NationalNumber},Please try to select an other Person",
                    "Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            PersonInformations = clsPerosn.Find(_NationalNumber);

            if (_Person == null)
            {

                MessageBox.Show($"Can't found the Person with ID {_NationalNumber},Please try to select an other PersonID",
                   "Not Found", MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            //Load Data To Card 
            _PersonInfo = clsPerosn.PersonInformations(PersonInformations.PersonID);

            if (_PersonInfo == null)
            {

                MessageBox.Show($"Can't load data,Person informations Error",
                      "Not Found", MessageBoxButton.OK, MessageBoxImage.Error);

                return;

            }

            PhonesList = clsPhone.GetPhoneListStringsByPersonID(PersonID);

            if (_PhonesList == null)
            {
                MessageBox.Show("Can't Load Prson's Phones, May be this person has not any Phone related them or There is Error occured when tring to retrive Data, Click 'Edit' Button or call Develoepr",
                    "Fail to Load", MessageBoxButton.OK, MessageBoxImage.Warning);


            }
            else
            {
                PhoneNumbersList.Items.Clear();
                _PhonesList.ForEach(p => { PhoneNumbersList.Items.Add(p); });
            }



            this.DataContext = _PersonInfo;
        }
        public void LoadData(int PersnID)
        {
            this.PersonID = PersnID;
            _LoadDataToCard();
        }

        public void LoadData(string NationalNumber)
        {
            this._NationalNumber = NationalNumber;
            _LoadDataToCardByNationalN();
        }

        public void Clear()
        {
            InitializeComponent();

        }

    }
}
