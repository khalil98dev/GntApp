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
using DTO_s;

namespace GntCore.Articles
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class ArticleEditDialog : Window
    {
        public ArticlesDTO.ArticlesListDTO Article { get; private set; }

        public ArticleEditDialog()
        {
            InitializeComponent();
            Title = "Add New Article";
        }

        public ArticleEditDialog(ArticlesDTO.ArticlesListDTO article) : this()
        {
            Title = "Edit Article";
            LoadArticleData(article);
        }

        private void LoadArticleData(ArticlesDTO.ArticlesListDTO article)
        {
            FamilyNameTextBox.Text = article.FamilyName;
            ArticleNameTextBox.Text = article.ArticleName;
            ArticleCodeTextBox.Text = article.ArticleCode;
            DescriptionTextBox.Text = article.Description;
            PriceTextBox.Text = article.Price.ToString("F2");
            QuantityTextBox.Text = article.Quantity.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    Article = new ArticlesDTO.ArticlesListDTO(
                        0, // ID will be set by the calling code
                        FamilyNameTextBox.Text.Trim(),
                        ArticleNameTextBox.Text.Trim(),
                        ArticleCodeTextBox.Text.Trim(),
                        DescriptionTextBox.Text.Trim(),
                        decimal.Parse(PriceTextBox.Text),
                        int.Parse(QuantityTextBox.Text)
                    );

                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving article: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            // Family Name validation
            if (string.IsNullOrWhiteSpace(FamilyNameTextBox.Text))
            {
                MessageBox.Show("Family Name is required.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FamilyNameTextBox.Focus();
                return false;
            }

            // Article Name validation
            if (string.IsNullOrWhiteSpace(ArticleNameTextBox.Text))
            {
                MessageBox.Show("Article Name is required.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ArticleNameTextBox.Focus();
                return false;
            }

            // Article Code validation
            if (string.IsNullOrWhiteSpace(ArticleCodeTextBox.Text))
            {
                MessageBox.Show("Article Code is required.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ArticleCodeTextBox.Focus();
                return false;
            }

            // Price validation
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price (0 or greater).", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PriceTextBox.Focus();
                return false;
            }

            // Quantity validation
            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity (0 or greater).", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return false;
            }

            return true;
        }
    }
}
