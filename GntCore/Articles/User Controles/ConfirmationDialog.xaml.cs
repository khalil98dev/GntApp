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

namespace GntCore.Articles.User_Controles
{
    /// <summary>
    /// Interaction logic for ConfirmationDialog.xaml
    /// </summary>
   
        public partial class ConfirmationDialog : UserControl
        {
            public ConfirmationDialog()
            {
                InitializeComponent();
            }

            public string Title
            {
                get => TitleTextBlock.Text;
                set => TitleTextBlock.Text = value;
            }

            public string Message
            {
                get => MessageTextBlock.Text;
                set => MessageTextBlock.Text = value;
            }


        }
}
