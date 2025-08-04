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
    /// Interaction logic for ucAddPhone.xaml
    /// </summary>
    public partial class ucAddPhone : UserControl
    {

        public event EventHandler<EventArgs> AddPhone; 

        void _AddPhoneHandler(object sender,EventArgs e)
        {
            if(AddPhone != null) AddPhone(sender, e);
        }
        public ucAddPhone()
        {
            InitializeComponent();
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            spSupPhones.Children.Add(new ucSupPhone()); 
        }

        public List<string> GetAllPhones()
        {
            List<string> Phones = new List<string>();
            string PrimaryPhone; 
            if ((PrimaryPhone =txbPrimaryPhone.Text.Trim()) != string.Empty)
            {
                Phones.Add(PrimaryPhone);
            }

            foreach (ucSupPhone Phone in spSupPhones.Children)
            {
                if (Phone.Visibility != Visibility.Collapsed)
                {
                    if(Phone.txbPhone.Text.Trim()!=string.Empty)
                    {
                        Phones.Add(Phone.txbPhone.Text.Trim());
                    }
                    
                }
            }

            return Phones;
        }
    }
}
