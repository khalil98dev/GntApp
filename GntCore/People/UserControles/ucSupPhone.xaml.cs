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

namespace GntCore.People.UserControles
{
    /// <summary>
    /// Interaction logic for ucSupPhone.xaml
    /// </summary>
    public partial class ucSupPhone : UserControl
    {
        public ucSupPhone()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed; 
        }

        public ucSupPhone(string Phone)
        {
            InitializeComponent();
            this.txbPhone.Text = Phone;
        }

    }
}
