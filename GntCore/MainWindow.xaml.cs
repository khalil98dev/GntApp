using System.Text;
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
using GntCore.Bill;
using GntCore.Delagtes;
using GntCore.People;
using GntCore.Transfert;
namespace GntCore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private clsUsers _CurrentUser = new clsUsers(); 

        string UserName {  get; set; }


        bool _IsInitialize = true;
        public MainWindow()
        {
            InitializeComponent();
            _IsInitialize = false;
            _CurrentUser.UserName = "khalil bachir";
            _CurrentUser.UserID = 63;
            UserName = _CurrentUser.UserName;   
            this.DataContext = _CurrentUser;

        }

        private void NavigationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavigationList.SelectedItem is ListBoxItem selectedItem && !_IsInitialize)
            {
                // Update page title based on selection
                string pageName = GetPageNameFromItem(selectedItem);
                this.PageTitle.Text = pageName;

                // Hide default content when navigating
                DefaultContent.Visibility = Visibility.Collapsed;

                // Handle navigation based on selected item
                NavigateToPage(selectedItem.Name);

                // Close drawer after selection (optional - comment out if you want it to stay open)
                MenuToggleButton.IsChecked = false;
            }
        }

        private string GetPageNameFromItem(ListBoxItem item)
        {
            switch (item.Name)
            {
                case "HomeItem":
                    return "Home";
                case "ManagePeopleItem":
                    return "Manage People";
                case "ManageUsersItem":
                    return "Manage Users";
                case "ManageClientsItem":
                    return "Manage Clients";
                case "ManageDelegatesItem":
                    return "Manage Delegates";
                case "ManageStockLocationsItem":
                    return "Manage Stock Locations";
                case "ShowStockBalanceItem":
                    return "Show Stock Balance";
                case "ConfirmBillsItem":
                    return "Confirm Bills";
                case "SettingsItem":
                    return "Settings";
                default:
                    return "Home";
            }
        }

        private void NavigateToPage(string itemName)
        {
            // Here you would navigate to different pages/user controls
            // For example:

            switch (itemName)
            {
                case "HomeItem":
                    // MainFrame.Navigate(new HomePage());
                    ShowDefaultContent();
                    break;
                case "ManagePeopleItem":
                    // MainFrame.Navigate(new ManagePeoplePage());
                    MainFrame.Navigate(new winPeopleManager());
                    break;
                case "ManageUsersItem":
                    // MainFrame.Navigate(new ManageUsersPage());
                    ShowPlaceholderContent("Manage Users functionality will be implemented here.");
                    break;
                case "ManageClientsItem":
                    // MainFrame.Navigate(new ManageClientsPage());
                    MainFrame.Navigate(new ManageClients());
                    break;
                case "ManageDelegatesItem":
                    // MainFrame.Navigate(new ManageDelegatesPage());
                    MainFrame.Navigate(new winManageDelegates());
                    break;
                case "ManageStockLocationsItem":
                    // MainFrame.Navigate(new ManageStockLocationsPage());
                    ShowPlaceholderContent("Manage Stock Locations functionality will be implemented here.");
                    break;
                case "ShowStockBalanceItem":
                    // MainFrame.Navigate(new ShowStockBalancePage());
                    //MainFrame.Navigate(new );
                    break;
                case "ConfirmBillsItem":
                    // MainFrame.Navigate(new ConfirmBillsPage());
                    MainFrame.Navigate(new winConfirmBills());
                    break;
                case "SettingsItem":
                    // MainFrame.Navigate(new SettingsPage());
                    ShowPlaceholderContent("Settings functionality will be implemented here.");
                    break;
                default:
                    ShowDefaultContent();
                    break;
            }
        }

        private void ShowDefaultContent()
        {
            MainFrame.Content = null;
            DefaultContent.Visibility = Visibility.Visible;
        }

        private void ShowPlaceholderContent(string message)
        {
            // Create a simple placeholder content
            var placeholder = new Grid();
            var textBlock = new TextBlock
            {
                Text = message,
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20)
            };


            placeholder.Children.Add(textBlock);

            MainFrame.Content = placeholder;
            DefaultContent.Visibility = Visibility.Collapsed;


        }

        private void Card_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new ManageClients());
        }
    }
}