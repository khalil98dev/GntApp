using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BL_Core;

namespace GntCore.Articles
{
    /// <summary>
    /// Event arguments for order article events
    /// </summary>
    public class OrderArticleEventArgs : EventArgs
    {
        public clsOrderArticle OrderArticle { get; }

        public OrderArticleEventArgs(clsOrderArticle orderArticle)
        {
            OrderArticle = orderArticle;
        }
    }

    /// <summary>
    /// Extensions for the clsOrderArticle class to support WPF binding
    /// </summary>
    public static class OrderArticleExtensions
    {
        /// <summary>
        /// Create a display-friendly version of the order article
        /// </summary>
        public static OrderArticleDisplayModel ToDisplayModel(this clsOrderArticle orderArticle)
        {
            return new OrderArticleDisplayModel
            {
                OrderID = orderArticle.OrderID,
                ArticleID = orderArticle.ArticleID,
                FamilyName = orderArticle.FamilyName,
                Quantity = orderArticle.Quantity,
                UnitPrice = orderArticle.UnitPrice,
                Discount = orderArticle.Discount,
                TTC = (decimal)orderArticle.TTC,
                OriginalOrderArticle = orderArticle
            };
        }
    }

    /// <summary>
    /// Display model for order articles with proper WPF binding support
    /// </summary>
    public class OrderArticleDisplayModel : INotifyPropertyChanged
    {
        private int _orderID;
        private int _articleID;
        private string _familyName;
        private int _quantity;
        private decimal _unitPrice;
        private decimal _discount;
        private decimal _ttc;

        public int OrderID
        {
            get => _orderID;
            set { _orderID = value; OnPropertyChanged(); }
        }

        public int ArticleID
        {
            get => _articleID;
            set { _articleID = value; OnPropertyChanged(); }
        }

        public string FamilyName
        {
            get => _familyName;
            set { _familyName = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                UpdateTTC();
            }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                _unitPrice = value;
                OnPropertyChanged();
                UpdateTTC();
            }
        }

        public decimal Discount
        {
            get => _discount;
            set
            {
                _discount = value;
                OnPropertyChanged();
                UpdateTTC();
            }
        }

        public decimal TTC
        {
            get => _ttc;
            set { _ttc = value; OnPropertyChanged(); }
        }

        public clsOrderArticle OriginalOrderArticle { get; set; }

        private void UpdateTTC()
        {
            TTC = (Quantity * UnitPrice) * (1 - Discount);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Interaction logic for OrderArticlesUserControl.xaml
    /// </summary>
    public partial class OrderArticlesUserControl : UserControl, INotifyPropertyChanged
    {
        private ObservableCollection<clsOrderArticle> _orderArticles;
        private int _orderID;
        private clsOrderArticle _selectedOrderArticle;

        public event PropertyChangedEventHandler PropertyChanged;

        // Events for parent form to handle
        public event EventHandler AddArticleClicked;
        public event EventHandler<OrderArticleEventArgs> EditArticleClicked;
        public event EventHandler<OrderArticleEventArgs> ArticleDeleted;
        public event EventHandler ArticlesRefreshed;

        public int OrderID
        {
            get => _orderID;
            set
            {
                _orderID = value;
                OnPropertyChanged(nameof(OrderID));
                UpdateOrderInfo();
            }
        }

        public ObservableCollection<clsOrderArticle> OrderArticles
        {
            get => _orderArticles;
            set
            {
                _orderArticles = value;
                OnPropertyChanged(nameof(OrderArticles));
                UpdateSummary();
            }
        }

        public clsOrderArticle SelectedOrderArticle
        {
            get => _selectedOrderArticle;
            set
            {
                _selectedOrderArticle = value;
                OnPropertyChanged(nameof(SelectedOrderArticle));
                UpdateButtonStates();
            }
        }

        public OrderArticlesUserControl()
        {
            InitializeComponent();
            InitializeData();
            DataContext = this;
        }

        private void InitializeData()
        {
            OrderArticles = new ObservableCollection<clsOrderArticle>();
            dgvOrderArticles.ItemsSource = OrderArticles;

            // Subscribe to collection changes
            OrderArticles.CollectionChanged += (s, e) => UpdateSummary();

            UpdateSummary();
            UpdateButtonStates();
        }

        #region Public Methods

        /// <summary>
        /// Load order articles for a specific order
        /// </summary>
        /// <param name="orderID">The order ID to load articles for</param>
        public void LoadOrderArticles(int orderID)
        {
            try
            {
                OrderID = orderID;
                OrderArticles.Clear();

                // Get articles from business layer
                var articles = GetOrderArticlesFromBL(orderID);

                foreach (var article in articles)
                {
                    OrderArticles.Add(article);
                }

                UpdateSummary();
                ShowStatusMessage($"Loaded {OrderArticles.Count} articles for Order #{orderID}");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading order articles: {ex.Message}");
            }
        }

        /// <summary>
        /// Add a new order article to the collection
        /// </summary>
        /// <param name="orderArticle">The order article to add</param>
        public void AddOrderArticle(clsOrderArticle orderArticle)
        {
            if (orderArticle != null)
            {
                OrderArticles.Add(orderArticle);
                dgvOrderArticles.SelectedItem = orderArticle;
                ShowStatusMessage("Article added successfully");
            }
        }

        /// <summary>
        /// Update an existing order article
        /// </summary>
        /// <param name="updatedArticle">The updated article</param>
        public void UpdateOrderArticle(clsOrderArticle updatedArticle)
        {
            if (updatedArticle == null) return;

            var existingArticle = OrderArticles.FirstOrDefault(a =>
                a.OrderID == updatedArticle.OrderID && a.ArticleID == updatedArticle.ArticleID);

            if (existingArticle != null)
            {
                var index = OrderArticles.IndexOf(existingArticle);
                OrderArticles[index] = updatedArticle;
                dgvOrderArticles.SelectedItem = updatedArticle;
                ShowStatusMessage("Article updated successfully");
            }
        }

        /// <summary>
        /// Remove an order article from the collection
        /// </summary>
        /// <param name="orderArticle">The article to remove</param>
        public void RemoveOrderArticle(clsOrderArticle orderArticle)
        {
            if (orderArticle != null && OrderArticles.Contains(orderArticle))
            {
                OrderArticles.Remove(orderArticle);
            }
        }

        /// <summary>
        /// Get the total amount of all articles
        /// </summary>
        /// <returns>Total amount</returns>
        public decimal GetTotalAmount()
        {
            return OrderArticles?.Sum(oa => (decimal)oa.TTC) ?? 0;
        }

        /// <summary>
        /// Get the count of articles
        /// </summary>
        /// <returns>Article count</returns>
        public int GetArticleCount()
        {
            return OrderArticles?.Count ?? 0;
        }

        /// <summary>
        /// Refresh the articles from the database
        /// </summary>
        public void RefreshArticles()
        {
            if (OrderID > 0)
            {
                LoadOrderArticles(OrderID);
                ArticlesRefreshed?.Invoke(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Event Handlers

        private void btnAddArticle_Click(object sender, RoutedEventArgs e)
        {
            AddArticleClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrderArticle != null)
            {
                EditArticleClicked?.Invoke(this, new OrderArticleEventArgs(SelectedOrderArticle));
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrderArticle == null)
            {
                ShowWarningMessage("Please select an article to delete.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete the article '{SelectedOrderArticle.FamilyName}' from this order?\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (DeleteOrderArticle(SelectedOrderArticle))
                    {
                        var deletedArticle = SelectedOrderArticle;
                        OrderArticles.Remove(SelectedOrderArticle);
                        ShowStatusMessage("Article deleted successfully");

                        // Raise event for parent form
                        ArticleDeleted?.Invoke(this, new OrderArticleEventArgs(deletedArticle));
                    }
                    else
                    {
                        ShowErrorMessage("Failed to delete the article. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Error deleting article: {ex.Message}");
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshArticles();
        }

        private void dgvOrderArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedOrderArticle = dgvOrderArticles.SelectedItem as clsOrderArticle;
        }

        #endregion

        #region Private Methods

        private void UpdateSummary()
        {
            var count = GetArticleCount();
            var total = GetTotalAmount();

            txtArticleCount.Text = $"{count} article{(count != 1 ? "s" : "")}";
            txtTotalArticles.Text = count.ToString();
            txtGrandTotal.Text = total.ToString("C2");
        }

        private void UpdateOrderInfo()
        {
            if (OrderID > 0)
            {
                txtOrderInfo.Text = $"Managing articles for Order #{OrderID}";
            }
            else
            {
                txtOrderInfo.Text = "No order selected";
            }
        }

        private void UpdateButtonStates()
        {
            var hasSelection = SelectedOrderArticle != null;
            btnEdit.IsEnabled = hasSelection;
            btnDelete.IsEnabled = hasSelection;
        }

        private void ShowStatusMessage(string message)
        {
            // You can implement a status bar or notification system here
            // For now, we'll use a simple approach
            MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        #endregion

        #region Business Layer Integration

        /// <summary>
        /// Get order articles from business layer - implement this method
        /// </summary>
        /// <param name="orderID">Order ID</param>
        /// <returns>List of order articles</returns>
        private List<clsOrderArticle> GetOrderArticlesFromBL(int orderID)
        {
            try
            {
                return clsOrderArticle.GetArticlesByOrderID(orderID);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve order articles: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Delete order article using business layer - implement this method
        /// </summary>
        /// <param name="orderArticle">Article to delete</param>
        /// <returns>True if successful</returns>
        private bool DeleteOrderArticle(clsOrderArticle orderArticle)
        {
            try
            {
                // TODO: Replace with your actual business layer call
                // Example: return clsOrderArticlesData.DeleteOrderArticle(orderArticle.OrderID, orderArticle.ArticleID);

                // Placeholder implementation
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete order article: {ex.Message}", ex);
            }
        }

        #endregion

        #region INotifyPropertyChanged Implementation

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}

    /// <summary>