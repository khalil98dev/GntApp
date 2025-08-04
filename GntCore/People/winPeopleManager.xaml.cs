using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using static GntCore.People.winPeopleManager;
using static MaterialDesignThemes.Wpf.Theme;

namespace GntCore.People
{
    /// <summary>
    /// Interaction logic for winPeopleManager.xaml
    /// </summary>
    public partial class winPeopleManager : Page
    {

        public List<PersonRecordDto> People { get; set; }
        
        public winPeopleManager()
        {
            InitializeComponent();
            People = clsPerosn.GetPeopleRecords();
            dgPeople.ItemsSource = People;
          
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAddNewPerson_Click(object sender, RoutedEventArgs e)
        {
            winAddUpdatePerson Person = new winAddUpdatePerson();
            Person.ShowDialog();
        }

        private void btnUpdateMenue_Click(object sender, RoutedEventArgs e)
        {
            var selectedPerson = dgPeople.CurrentItem as PersonRecordDto;
         
            winAddUpdatePerson Person = new winAddUpdatePerson(selectedPerson.PersonID);
            Person.ShowDialog();

        }

        private void btnDeleteMenue_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnPersonDetails_Click(object sender, RoutedEventArgs e)
        {
            var PersonID =((PersonRecordDto) this.dgPeople.SelectedItem).PersonID; 


            winPersonCard Card  = new winPersonCard(PersonID);
            Card.ShowDialog();  
        }

        private void btnAddPerson_Click(object sender, RoutedEventArgs e)
        {
            winAddUpdatePerson Person = new winAddUpdatePerson();
            Person.ShowDialog();
        }
    }
}
