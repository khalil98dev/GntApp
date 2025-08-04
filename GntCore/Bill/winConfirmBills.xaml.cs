using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace GntCore.Bill
{
    /// <summary>
    /// Interaction logic for winConfirmBills.xaml
    /// </summary>

    public partial class winConfirmBills : Page, INotifyPropertyChanged
    {
        private ObservableCollection<BillsDTO.BillInfoDTO> _allBills;
        private ObservableCollection<BillsDTO.BillInfoDTO> _filteredBills;


        private string _currentLanguage = "English";
        private Dictionary<string, Dictionary<string, string>> _translations;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<BillsDTO.BillInfoDTO> FilteredBills
        {
            get { return _filteredBills; }
            set
            {
                _filteredBills = value;
                OnPropertyChanged(nameof(FilteredBills));

            }
        }

        public ObservableCollection<BillsDTO.BillInfoDTO> AllBills
        {
            get { return _allBills; }
            set
            {
                _allBills = value;
                OnPropertyChanged(nameof(AllBills));
            }
        }

        public winConfirmBills()
        {
            InitializeComponent();
            InitializeTranslations();
            InitializeSampleData();   
            UpdateComboBoxItems();  

            // Set default filter selections
            WeeklyFilter.SelectedIndex = 0;
            DelegateFilter.SelectedIndex = 0;
            ClientFilter.SelectedIndex = 0;
        }

        private void InitializeTranslations()
        {
            _translations = new Dictionary<string, Dictionary<string, string>>
            {
                ["English"] = new Dictionary<string, string>
                {
                    ["Title"] = "Confirm Bills System",
                    ["Filters"] = "Filters",
                    ["Weekly"] = "Weekly:",
                    ["Delegate"] = "Delegate:",
                    ["Client"] = "Client:",
                    ["ClearFilters"] = "Clear Filters",
                    ["BillsList"] = "Bills List",
                    ["BillID"] = "Bill ID",
                    ["ClientName"] = "Client Name",
                    ["DelegateName"] = "Delegate Name",
                    ["CreatedDate"] = "Created Date",
                    ["Status"] = "Status",
                    ["Actions"] = "Actions",
                    ["ShowArticles"] = "Show Articles",
                    ["AllWeeks"] = "All Weeks",
                    ["ThisWeek"] = "This Week",
                    ["LastWeek"] = "Last Week",
                    ["Last2Weeks"] = "Last 2 Weeks",
                    ["AllDelegates"] = "All Delegates",
                    ["AllClients"] = "All Clients",
                    ["Pending"] = "Pending",
                    ["Confirmed"] = "Confirmed"
                },
                ["French"] = new Dictionary<string, string>
                {
                    ["Title"] = "Système de Confirmation des Factures",
                    ["Filters"] = "Filtres",
                    ["Weekly"] = "Hebdomadaire:",
                    ["Delegate"] = "Délégué:",
                    ["Client"] = "Client:",
                    ["ClearFilters"] = "Effacer les Filtres",
                    ["BillsList"] = "Liste des Factures",
                    ["BillID"] = "ID Facture",
                    ["ClientName"] = "Nom du Client",
                    ["DelegateName"] = "Nom du Délégué",
                    ["CreatedDate"] = "Date de Création",
                    ["Status"] = "Statut",
                    ["Actions"] = "Actions",
                    ["ShowArticles"] = "Voir Articles",
                    ["AllWeeks"] = "Toutes les Semaines",
                    ["ThisWeek"] = "Cette Semaine",
                    ["LastWeek"] = "Semaine Dernière",
                    ["Last2Weeks"] = "2 Dernières Semaines",
                    ["AllDelegates"] = "Tous les Délégués",
                    ["AllClients"] = "Tous les Clients",
                    ["Pending"] = "En Attente",
                    ["Confirmed"] = "Confirmé"
                },
                ["Arabic"] = new Dictionary<string, string>
                {
                    ["Title"] = "نظام تأكيد الفواتير",
                    ["Filters"] = "المرشحات",
                    ["Weekly"] = "أسبوعي:",
                    ["Delegate"] = "المندوب:",
                    ["Client"] = "العميل:",
                    ["ClearFilters"] = "مسح المرشحات",
                    ["BillsList"] = "قائمة الفواتير",
                    ["BillID"] = "رقم الفاتورة",
                    ["ClientName"] = "اسم العميل",
                    ["DelegateName"] = "اسم المندوب",
                    ["CreatedDate"] = "تاريخ الإنشاء",
                    ["Status"] = "الحالة",
                    ["Actions"] = "الإجراءات",
                    ["ShowArticles"] = "عرض المقالات",
                    ["AllWeeks"] = "كل الأسابيع",
                    ["ThisWeek"] = "هذا الأسبوع",
                    ["LastWeek"] = "الأسبوع الماضي",
                    ["Last2Weeks"] = "آخر أسبوعين",
                    ["AllDelegates"] = "كل المندوبين",
                    ["AllClients"] = "كل العملاء",
                    ["Pending"] = "قيد الانتظار",
                    ["Confirmed"] = "مؤكد"
                }
            };
        }

        private async Task  InitializeSampleData()
        {
            var bills  = await  clsBill.GetAllBillsAsync();

            _allBills = new ObservableCollection<BillsDTO.BillInfoDTO>(bills);
          
            FilteredBills = new ObservableCollection<BillsDTO.BillInfoDTO>(_allBills);

            BillsDataGrid.ItemsSource = FilteredBills;
        }

        private void SwitchLanguage_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                _currentLanguage = button.Tag.ToString();
                UpdateLanguage();
            }
        }

        private void UpdateLanguage()
        {
            var texts = _translations[_currentLanguage];

            // Update window title
            this.Title = texts["Title"];

            // Update UI elements
            HeaderText.Text = texts["Title"];
            FiltersHeaderText.Text = texts["Filters"];
            WeeklyFilterLabel.Text = texts["Weekly"];
            DelegateFilterLabel.Text = texts["Delegate"];
            ClientFilterLabel.Text = texts["Client"];
            ClearFiltersBtn.Content = texts["ClearFilters"];
            BillsHeaderText.Text = texts["BillsList"];

            // Update DataGrid headers
            UpdateDataGridHeaders(texts);

            // Update ComboBox items
            UpdateComboBoxItems();

            // Set text direction for Arabic
            if (_currentLanguage == "Arabic")
            {
                this.FlowDirection = FlowDirection.RightToLeft;
            }
            else
            {
                this.FlowDirection = FlowDirection.LeftToRight;
            }
        }

        private void UpdateDataGridHeaders(Dictionary<string, string> texts)
        {
            foreach (var column in BillsDataGrid.Columns)
            {
                string currentHeader = column.Header?.ToString() ?? "";

                // Check for Bill ID column
                if (currentHeader.Contains("Bill") || currentHeader.Contains("رقم") || currentHeader.Contains("ID"))
                {
                    column.Header = texts["BillID"];
                }
                // Check for Client Name column
                else if (currentHeader.Contains("Client") || currentHeader.Contains("عميل") || currentHeader.Contains("Nom du Client"))
                {
                    column.Header = texts["ClientName"];
                }
                // Check for Delegate Name column
                else if (currentHeader.Contains("Delegate") || currentHeader.Contains("مندوب") || currentHeader.Contains("Délégué"))
                {
                    column.Header = texts["DelegateName"];
                }
                // Check for Created Date column
                else if (currentHeader.Contains("Date") || currentHeader.Contains("تاريخ") || currentHeader.Contains("Création"))
                {
                    column.Header = texts["CreatedDate"];
                }
                // Check for Status column
                else if (currentHeader.Contains("Status") || currentHeader.Contains("حالة") || currentHeader.Contains("Statut"))
                {
                    column.Header = texts["Status"];
                }
                // Check for Actions column
                else if (currentHeader.Contains("Actions") || currentHeader.Contains("إجراءات"))
                {
                    column.Header = texts["Actions"];
                }
            }
        }

        private void UpdateComboBoxItems()
        {
            var texts = _translations[_currentLanguage];

            // Store current selections
            int weeklyIndex = WeeklyFilter.SelectedIndex;


            // Update Weekly Filter
            WeeklyFilter.Items.Clear();
            WeeklyFilter.Items.Add(texts["AllWeeks"]);
            WeeklyFilter.Items.Add(texts["ThisWeek"]);
            WeeklyFilter.Items.Add(texts["LastWeek"]);
            WeeklyFilter.Items.Add(texts["Last2Weeks"]);
            WeeklyFilter.SelectedIndex = weeklyIndex >= 0 ? weeklyIndex : 0;

            UpdateClientAndDelegateCombobox();



        }

        private void UpdateClientAndDelegateCombobox()
        {
            var texts = _translations[_currentLanguage];
            int delegateIndex = DelegateFilter.SelectedIndex;
            int clientIndex = ClientFilter.SelectedIndex;
            // Update Delegate Filter
            DelegateFilter.Items.Clear();
            DelegateFilter.Items.Add(texts["AllDelegates"]);

            if (_filteredBills.Count > 0)
            {
                foreach (var item in FilteredBills)
                {
                    DelegateFilter.Items.Add(item.DelegateName);
                }

            }

            DelegateFilter.SelectedIndex = delegateIndex >= 0 ? delegateIndex : 0;

            // Update Client Filter
            ClientFilter.Items.Clear();
            ClientFilter.Items.Add(texts["AllClients"]);

            if (_filteredBills.Count > 0)
            {
                foreach (var item in _allBills)
                {
                    ClientFilter.Items.Add(item.ClientName);
                }

            }

            ClientFilter.SelectedIndex = clientIndex >= 0 ? clientIndex : 0;
        }
        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allBills == null || FilteredBills == null) return;
            var texts = _translations[_currentLanguage];

            var filtered = _allBills.AsEnumerable();

            DateTime filterDate = DateTime.Now;
            
            // Weekly Filter
            if (WeeklyFilter.SelectedIndex > 0)
            {
                switch (WeeklyFilter.SelectedIndex)
                {
                    case 1: // This Week
                        filtered = filtered.Where(b => b.BillDate >= filterDate.AddDays(-7));
                        break;
                    case 2: // Last Week
                        filtered = filtered.Where(b => b.BillDate >= filterDate.AddDays(-14) && b.BillDate < filterDate.AddDays(-7));
                        break;
                    case 3: // Last 2 Weeks
                        filtered = filtered.Where(b => b.BillDate >= filterDate.AddDays(-14));
                        break;
                }
            }


            // Delegate Filter
            if (DelegateFilter.SelectedIndex > 0 && DelegateFilter.SelectedItem != null)
            {
                string selectedDelegate = DelegateFilter.SelectedItem.ToString();
                if (!string.IsNullOrEmpty(selectedDelegate) && !selectedDelegate.Contains("All") && !selectedDelegate.Contains("كل") && !selectedDelegate.Contains("Tous"))
                {
                    filtered = filtered.Where(b => b.DelegateName == selectedDelegate);
                }
            }


            // Client Filter
            if (ClientFilter.SelectedIndex > 0 && ClientFilter.SelectedItem != null)
            {
                string selectedClient = ClientFilter.SelectedItem.ToString();
                if (!string.IsNullOrEmpty(selectedClient) && !selectedClient.Contains("All") &&
                    !selectedClient.Contains("كل") && !selectedClient.Contains("Tous"))
                {
                    filtered = filtered.Where(b => b.DelegateName == selectedClient);
                }
   
            }

            FilteredBills.Clear();
            foreach (var bill in filtered)
            {
                FilteredBills.Add(bill);
            }

        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            WeeklyFilter.SelectedIndex = 0;
            DelegateFilter.SelectedIndex = 0;
            ClientFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void ShowBillArticles_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                int billID = int.Parse(button.Tag.ToString());
                
                winBillManager Confirme = new winBillManager(billID);
                Confirme.ShowDialog();
                InitializeSampleData();

            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private void OnFilterItemChanges()
        {

        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            InitializeSampleData();
        }
    }


}
