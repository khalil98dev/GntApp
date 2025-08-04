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
using GntCore.Articles;

namespace GntCore.Bill
{
    /// <summary>
    /// Interaction logic for winBillManager.xaml
    /// </summary>
    public partial class winBillManager : Window, INotifyPropertyChanged
    {
        private ObservableCollection<clsOrderArticle> _articles;

        private decimal _billTotal;
        private int _BillID {  get; set; }  

        private clsBill _CurrentBill {  get; set; } 


        public ObservableCollection<clsOrderArticle> Articles
        {
            get { return _articles; }
            set
            {
                _articles = value;
                txtBillTotal.Text = UpdateTTC().ToString();
                OnPropertyChanged(nameof(Articles));
                

            }
        }

      private decimal UpdateTTC()
        {
            decimal Total = 0; 

            foreach (var item in Articles)
            {
                Total += item.TTC;  
            }

            return Total;
        }

        public decimal BillTotal
        {
            get { return _billTotal; }
            set
            {
                _billTotal = value;
                OnPropertyChanged(nameof(BillTotal));
                txtBillTotal.Text = $"{value} DA";
                txtTotalAmount.Text = value.ToString("F2");
                UpdatePaymentProgress();
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public winBillManager()
        {
            InitializeComponent();
            InitializeData();
            SetupEventHandlers();
            
        }

        public winBillManager(int BillID)
        {
            InitializeComponent();
            this._BillID = BillID;

            InitializeData();
            SetupEventHandlers();
            _StatusHandler();



        }

        private bool _IsPending()
        {
            return _CurrentBill.Status == clsBill.eStatus.ePending; 
        }

        private void _StatusHandler()
        {
            if (!_IsPending())
            {
                btnCancel.IsEnabled = false;
                btnConfirmBill.IsEnabled = false;
                btnAddArticle.IsEnabled = false;
            }
            else
            {
                btnCancel.IsEnabled = true;
                btnConfirmBill.IsEnabled = true;
                btnAddArticle.IsEnabled = true;
            }
        }


        private void InitializeData()
        {
            if(_BillID >0)
            {
                _CurrentBill = clsBill.Find(_BillID);

                Articles = new ObservableCollection<clsOrderArticle>(_CurrentBill.ArticleList);
                
                dgArticles.ItemsSource = Articles;

            }
                // Initialize Articles collection
          
          
            LoadSampleData();
        }

        private void SetupEventHandlers()
        {
            // Update total when articles collection changes
           // Articles.CollectionChanged += (s, e) => CalculateTotal();

            // Update payment progress when paid amount changes
            txtPaidAmount.TextChanged += (s, e) => UpdatePaymentProgress();

            // Search functionality
            txtSearchArticle.TextChanged += FilterArticles;
        }

        private void LoadSampleData()
        {
            this.DataContext = _CurrentBill;

            txtClientName.Text = _CurrentBill.ClientName;
            txtDelegateName.Text= _CurrentBill.DelegateName;    


            CalculateTotal();
        }

       

        private void CalculateTotal()
        {
            decimal total = (decimal)Articles.Sum(a => a.TTC );
            BillTotal = total;

            // Update rest amount
            if (decimal.TryParse(txtPaidAmount.Text, out decimal paidAmount))
            {
                txtRestAmount.Text = (total - paidAmount).ToString("F2");
            }
        }

        private void UpdatePaymentProgress()
        {
            if (decimal.TryParse(txtPaidAmount.Text, out decimal paidAmount) && BillTotal > 0)
            {
                double progress = (double)(paidAmount / BillTotal) * 100;
                progress = Math.Min(progress, 100); // Cap at 100%

                pbPaymentProgress.Value = progress;
                txtPaymentProgress.Text = $"{progress:F0}%";

                // Update rest amount
                decimal restAmount = BillTotal - paidAmount;
                txtRestAmount.Text = Math.Max(restAmount, 0).ToString("F2");
            }
        }

        private void FilterArticles(object sender, TextChangedEventArgs e)
        {
            string searchText = txtSearchArticle.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgArticles.ItemsSource = Articles;
            }
            else
            {
                var filteredArticles = Articles.Where(a =>
                    a.ArticleInfo.ArticleCode.ToLower().Contains(searchText) ||
                    a.ArticleInfo.Name.ToLower().Contains(searchText) ||
                    a.ArticleInfo.FamilyInfo.FamilyName.ToLower().Contains(searchText)
                ).ToList();

                dgArticles.ItemsSource = filteredArticles;
            }
        }

        private void ReciverArticlesHandler(object sender,ArticlesListArgs e)
        {

            foreach (clsOrderArticle item in e.SelectedArticles)
            {
                Articles.Add(item);
            }

            dgArticles.ItemsSource= Articles;   
        }
        private void btnAddArticle_Click(object sender, RoutedEventArgs e)
        {
            winArticles AddArticle = new winArticles();
            AddArticle.SelectedArticlesChanged += ReciverArticlesHandler;
            AddArticle.ShowDialog();
        }

        private void btnDeleteArticle_Click(object sender, RoutedEventArgs e)
        {

            var button = sender as Button;
            var article = button?.CommandParameter as clsOrderArticle;
            if (article != null && Articles.Contains(article))
            {
                Articles.Remove(article);
            }

        }

        private void btnConfirmBill_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Veuillez saisir le nom du client.", "Champ requis",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtClientName.Focus();
                return;
            }

            if (!Articles.Any())
            {
                MessageBox.Show("Veuillez ajouter au moins un article à la facture.", "Articles requis",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            // Show confirmation
            var result = MessageBox.Show(
                $"Confirmer la facture d'un montant de {BillTotal:C} DA ?",
                "Confirmer la facture",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Here you can call your custom function

                //AddArticlesListes

                _CurrentBill.CurrentList = new List<BillsDTO.OrderArticleType>();
                _CurrentBill.CurrentList.Clear();

                foreach (var item in Articles)
                {
                    _CurrentBill.CurrentList.Add(new BillsDTO.OrderArticleType(item.ArticleID,item.Quantity, (double)item.UnitPrice,
                        item.Discount,(double)item.TTC));
                }


                _CurrentBill.Save();

                _CurrentBill.ConfirmBill();
                OnBillConfirmed();
            }
        }

        // This method will be called when the bill is confirmed
        // You can replace this with your own implementation
        private void OnBillConfirmed()
        {
            try
            {
                
                MessageBox.Show("Facture confirmée avec succès!", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Optionally close the window or reset for new bill
                // this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la confirmation de la facture: {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if(_CurrentBill.Cancel())
            {

                try
                {

                    MessageBox.Show("Bill cacelled avec succès!", "Succès",
                        MessageBoxButton.OK, MessageBoxImage.Information);


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la confirmation de la facture: {ex.Message}",
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                this.Close();
            }else
            {
                MessageBox.Show("Can't cancell bill", "Error", MessageBoxButton.OK,MessageBoxImage.Error);
            }

        }
    }

   

}