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

namespace GntCore.People
{
    /// <summary>
    /// Interaction logic for winPersonCard.xaml
    /// </summary>
    public partial class winPersonCard : Window
    {
        private int _PersonID {  get; set; }    
        public int PersonID
        {
            get
            {
                return _PersonID;
            }
            set { _PersonID = value; }
        }
        public winPersonCard(int PersonID)
        {
            InitializeComponent();
            this.PersonID = PersonID;
            _LoadDataToCard();
        }

        private void _LoadDataToCard()
        {
            ucPersonCard.LoadData(PersonID);
        }

        public winPersonCard()
        {
            InitializeComponent();  
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            winAddUpdatePerson Update = new winAddUpdatePerson(PersonID);   
            Update.ShowDialog();
            _LoadDataToCard();

        }

        public void Clear()
        {

        }
    }
}
