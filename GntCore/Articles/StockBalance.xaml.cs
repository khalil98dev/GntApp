using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using GntCore.Articles.User_Controles;
using DTO_s;
using BL_Core;

namespace GntCore.Articles
{
    public partial class StockBalance : Window, INotifyPropertyChanged
    {
        private ObservableCollection<ArticlesDTO.ArticlesListDTO> _articles  ;
        private ObservableCollection<ArticlesDTO.ArticlesListDTO> _filteredArticles;

        private int _DelegateID = -1; 
        public StockBalance()
        {
           
            InitializeComponent();
            DataContext = this;
            FilteredArticles = new ObservableCollection<ArticlesDTO.ArticlesListDTO>();

            Articles = new ObservableCollection<ArticlesDTO.ArticlesListDTO>();
            
        }
        public StockBalance(int DelegateID)
        {

            InitializeComponent();
            DataContext = this;
            this._DelegateID = DelegateID;
            FilteredArticles = new ObservableCollection<ArticlesDTO.ArticlesListDTO>();
            Articles = new ObservableCollection<ArticlesDTO.ArticlesListDTO>(); 
           

            LoadArticles(clsStockBalance.GetStockBalanceByDelegateID(DelegateID));
        }

        public ObservableCollection<ArticlesDTO.ArticlesListDTO> Articles
        {
            get => _articles;
            set
            {
                _articles = value;
                OnPropertyChanged();
                FilterArticles();
            }
        }

        public ObservableCollection<ArticlesDTO.ArticlesListDTO> FilteredArticles
        {
            get => _filteredArticles;
            set
            {
                _filteredArticles = value;
                OnPropertyChanged();
            }
        }

        private string _searchText {  get; set; }
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterArticles();
            }
        }

        // Method to load articles from external source
        public void LoadArticles(List<ArticlesDTO.ArticlesListDTO> articlesList)
        {
            Articles.Clear();
            foreach (var article in articlesList)
            {
                Articles.Add(article);
            }

            ArticlesDataGrid.ItemsSource = Articles;
        }

        // Event handlers
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchText = ((TextBox)sender).Text;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Open add article dialog
            var dialog = new ArticleEditDialog();
            var result = dialog.ShowDialog();

            if (result == true && dialog.Article != null)
            {
                // Generate new ID (you might want to get this from your database)
                int newId = Articles.Count > 0 ? Articles.Max(a => a.ArticleID) + 1 : 1;

                var newArticle = new ArticlesDTO.ArticlesListDTO(
                    newId,
                    dialog.Article.FamilyName,
                    dialog.Article.ArticleName,
                    dialog.Article.ArticleCode,
                    dialog.Article.Description,
                    dialog.Article.Price,
                    dialog.Article.Quantity
                );

                Articles.Add(newArticle);
                OnArticleAdded?.Invoke(newArticle);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ArticlesDTO.ArticlesListDTO article)
            {
                var dialog = new ArticleEditDialog(article);
                var result = dialog.ShowDialog();

                if (result == true && dialog.Article != null)
                {
                    // Update the article in the collection
                    var index = Articles.IndexOf(article);
                    if (index >= 0)
                    {
                        var updatedArticle = new ArticlesDTO.ArticlesListDTO(
                            article.ArticleID,
                            dialog.Article.FamilyName,
                            dialog.Article.ArticleName,
                            dialog.Article.ArticleCode,
                            dialog.Article.Description,
                            dialog.Article.Price,
                            dialog.Article.Quantity
                        );

                        Articles[index] = updatedArticle;
                        OnArticleUpdated?.Invoke(updatedArticle);
                    }
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ArticlesDTO.ArticlesListDTO article)
            {
                var result = await ShowConfirmationDialog(
                    "Delete Article",
                    $"Are you sure you want to delete '{article.ArticleName}'?");

                if (result)
                {
                    Articles.Remove(article);
                    OnArticleDeleted?.Invoke(article);
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            OnRefreshRequested?.Invoke();
        }

        // Helper methods
        private void FilterArticles()
        {
            if (Articles == null)
                return;

            FilteredArticles.Clear();

            var filtered = string.IsNullOrEmpty(SearchText)
                ? Articles
                : Articles.Where(a =>
                    a.ArticleName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    a.FamilyName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    a.ArticleCode.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    a.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var article in filtered)
            {
                FilteredArticles.Add(article);
            }
        }

        private async Task<bool> ShowConfirmationDialog(string title, string message)
        {
            var dialog = new ConfirmationDialog
            {
                Title = title,
                Message = message
            };

            var result = await DialogHost.Show(dialog);
            return result is bool boolResult && boolResult;
        }

        // Events for parent components to handle
        public event Action<ArticlesDTO.ArticlesListDTO> OnArticleAdded;
        public event Action<ArticlesDTO.ArticlesListDTO> OnArticleUpdated;
        public event Action<ArticlesDTO.ArticlesListDTO> OnArticleDeleted;
        public event Action OnRefreshRequested;

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}