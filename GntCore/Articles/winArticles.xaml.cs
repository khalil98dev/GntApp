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

namespace GntCore.Articles
{
    /// <summary>
    /// Interaction logic for winArticles.xaml
    /// </summary>
    /// 
    public class ArticlesListArgs : EventArgs
    {
        public List<clsOrderArticle> SelectedArticles { get; }

        public ArticlesListArgs(List<clsOrderArticle> selectedArticles)
        {
            SelectedArticles = selectedArticles;
        }
    }
    public partial class winArticles : Window
    {

        public event EventHandler<ArticlesListArgs> SelectedArticlesChanged;  

        public void OnConfirmeSelectedArticlesHandler(List<clsOrderArticle> Articles)
        {
            if (SelectedArticlesChanged != null)
            {
                SelectedArticlesChanged?.Invoke(this, new ArticlesListArgs(Articles));
            }
        }

        public void ConfirmArticlesHandler()
        {
            var items = SelectedArticlesListBox.Items;
            List<clsOrderArticle> list = new();

            foreach (var item in items)
            {
                if (item is clsOrderArticle article)
                {
                    list.Add(article);
                }
            }

            OnConfirmeSelectedArticlesHandler(list);

            MessageBox.Show("All Selected Articles are sent", "Done",
                MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private List<clsOrderArticle> _allArticles;

        private ICollectionView _articlesView;

        private ObservableCollection<clsOrderArticle> _selectedArticles;

        // Add this in your constructor after InitializeComponent()

        public winArticles()
        {
            InitializeComponent();
            InitializeData();
            SetupDataGrid();
            _selectedArticles = new ObservableCollection<clsOrderArticle>();
            SelectedArticlesListBox.ItemsSource = _selectedArticles;
           

        }

        private void InitializeData()
        {

            // Sample data - replace with your actual data source
            _allArticles = clsOrderArticle.GetAllArticles();    


        }

        private void SetupDataGrid()
        {
            _articlesView = CollectionViewSource.GetDefaultView(_allArticles);
            ArticlesDataGrid.ItemsSource = _articlesView;
            UpdateStatusBar();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterArticles();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            FilterArticles();
        }

        private void FilterArticles()
        {
            string searchText = SearchTextBox.Text?.Trim().ToLower() ?? string.Empty;

            if (string.IsNullOrEmpty(searchText))
            {
                _articlesView.Filter = null;
                StatusTextBlock.Text = "Ready";
            }
            else
            {
                _articlesView.Filter = item =>
                {
                    if (item is clsOrderArticle article)
                    {
                        return article.ArticleCode.ToLower().Contains(searchText) ||
                               article.ArticleName.ToLower().Contains(searchText) ||
                               article.FamilyName.ToLower().Contains(searchText);
                    }
                    return false;
                };
                StatusTextBlock.Text = $"Searching for: {SearchTextBox.Text}";
            }

  
            UpdateStatusBar();
        }

        private void ArticlesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AddSelectedButton.IsEnabled = ArticlesDataGrid.SelectedItems.Count > 0;
            // Update selected count in status bar
            SelectedCountTextBlock.Text = $"{ArticlesDataGrid.SelectedItems.Count} selected";
        }

        private void UpdateStatusBar()
        {
            int count = _articlesView.Cast<clsOrderArticle>().Count();
            CountTextBlock.Text = $"{count} article{(count != 1 ? "s" : "")}";
        }

        private void AddSelectedButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ArticlesDataGrid.SelectedItems == null || ArticlesDataGrid.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select articles to add.", "No Selection",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int addedCount = 0;

                // Convert to list to avoid collection modification issues
                var itemsToAdd = ArticlesDataGrid.SelectedItems.Cast<clsOrderArticle>().ToList();

                foreach (var selectedArticle in itemsToAdd)
                {
                    // Check if article is already in the selected list (avoid duplicates)
                    bool alreadyExists = _selectedArticles.Any(a => a.ArticleCode == selectedArticle.ArticleCode);

                    if (!alreadyExists)
                    {
                        _selectedArticles.Add(selectedArticle);
                        addedCount++;
                    }
                }

                // Update UI
                UpdateSelectedArticlesStatus();

                // Clear selection in main grid
                ArticlesDataGrid.SelectedItems.Clear();

                // Show feedback message
                if (addedCount > 0)
                {
                    StatusTextBlock.Text = $"Added {addedCount} article{(addedCount != 1 ? "s" : "")} to selection";

                    // Enable confirm button if there are selected articles
                    ConfirmSelectionButton.IsEnabled = _selectedArticles.Count > 0;
                }
                else
                {
                    StatusTextBlock.Text = "No new articles added (duplicates ignored)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding articles: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Remove from selection button click event
        private void RemoveFromSelection_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is clsOrderArticle articleToRemove)
                {
                    _selectedArticles.Remove(articleToRemove);

                    // Update UI
                    UpdateSelectedArticlesStatus();

                    // Disable confirm button if no articles left
                    ConfirmSelectionButton.IsEnabled = _selectedArticles.Count > 0;

                    StatusTextBlock.Text = $"Removed {articleToRemove.ArticleName} from selection";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing article: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Helper method to update selected articles count
        private void UpdateSelectedArticlesStatus()
        {
            int selectedCount = _selectedArticles.Count;
            SelectedCountTextBlock.Text = $"{selectedCount} in selection";

            // Update the GroupBox header to show count
            try
            {
                // Find the GroupBox parent
                DependencyObject parent = SelectedArticlesListBox.Parent;
                while (parent != null && !(parent is GroupBox))
                {
                    parent = VisualTreeHelper.GetParent(parent);
                }

                if (parent is GroupBox groupBox)
                {
                    groupBox.Header = $"Selected Articles ({selectedCount})";
                }
            }
            catch
            {
                // Ignore if we can't update the header
            }
        }

        private void ConfirmSelectionButton_Click(object sender, RoutedEventArgs e)
        {
            if(SelectedArticlesListBox.Items.Count<0)
            {
                MessageBox.Show("Please add Items firstly","Empty List ",MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return; 
            }

            ConfirmArticlesHandler();


        }


    }
    }

