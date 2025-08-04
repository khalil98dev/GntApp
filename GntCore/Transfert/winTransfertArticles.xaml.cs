using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using OfficeOpenXml;
using ExcelDataReader;
using System.Text;
using BL_Core;
using GntCore.Articles;


namespace GntCore.Transfert
{

    public partial class winTransfertArticles : Window, INotifyPropertyChanged
    {
        private ObservableCollection<clsArticle> _articles;
        private string _fileName;
        private int _recordsCount;
        private Visibility _fileInfoVisibility = Visibility.Collapsed;
        private int _DelegateID = -1;
        private clsDelegate _CurrentDelegate {  get; set; } 
        public ObservableCollection<clsArticle> Articles
        {
            get => _articles;
            set
            {
                _articles = value;
                OnPropertyChanged(nameof(Articles));
                OnPropertyChanged(nameof(ArticlesCount));
            }
        }

        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnPropertyChanged(nameof(FileName));
            }
        }

        public int RecordsCount
        {
            get => _recordsCount;
            set
            {
                _recordsCount = value;
                OnPropertyChanged(nameof(RecordsCount));
            }
        }

        public Visibility FileInfoVisibility
        {
            get => _fileInfoVisibility;
            set
            {
                _fileInfoVisibility = value;
                OnPropertyChanged(nameof(FileInfoVisibility));
            }
        }

        public int ArticlesCount => Articles?.Count ?? 0;

        public winTransfertArticles()
        {
            InitializeComponent();
            Articles = new ObservableCollection<clsArticle>();
            DataContext = this;

            ExcelPackage.License.SetNonCommercialPersonal("khalil Bachir");

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        }

        public winTransfertArticles(int DelegateID)
        {
            InitializeComponent();
            Articles = new ObservableCollection<clsArticle>();
            DataContext = this;
            this._DelegateID = DelegateID;
            _CurrentDelegate = clsDelegate.Find(_DelegateID);

            if (_CurrentDelegate == null)
            {
                MessageBox.Show("There is no Delegate Selected yet,Please select Delegate and try again", "No Delegate",
                                 MessageBoxButton.OK,
                                 MessageBoxImage.Information);
                return;

            }
            ExcelPackage.License.SetNonCommercialPersonal("khalil Bachir");

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        }
        private void DropArea_Drop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files.Length > 0)
                    {
                        string filePath = files[0];
                        if (IsExcelFile(filePath))
                        {
                            ProcessExcelFile(filePath);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez sélectionner un fichier Excel (.xlsx ou .xls).",
                                          "Format de fichier non supporté",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du traitement du fichier: {ex.Message}",
                              "Erreur",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void DropArea_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
        }

        private void DropArea_DragLeave(object sender, DragEventArgs e)
        {
            // Optional: Add visual feedback when leaving drag area
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Sélectionner un fichier Excel"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                ProcessExcelFile(openFileDialog.FileName);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is clsArticle article)
            {
                var result = MessageBox.Show($"Êtes-vous sûr de vouloir supprimer l'article '{article.Name}'?",
                                           "Confirmer la suppression",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Articles.Remove(article);
                    UpdateFileInfo();
                }
            }
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (Articles.Count > 0)
            {
                var result = MessageBox.Show("Êtes-vous sûr de vouloir effacer tous les articles?",
                                           "Confirmer l'effacement",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Articles.Clear();
                    FileInfoVisibility = Visibility.Collapsed;
                    FileName = string.Empty;
                    RecordsCount = 0;
                }
            }
        }

        private void ProcessTransferButton_Click(object sender, RoutedEventArgs e)
        {
            if (Articles.Count == 0)
            {
                MessageBox.Show("Aucun article à traiter. Veuillez d'abord charger un fichier Excel.",
                              "Aucun article",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                return;
            }

            if (_DelegateID == -1)
            {
                MessageBox.Show("There is no Delegate Selected yet,Please select Delegate and try again","No Delegate",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                return;
            }

          



            var result = MessageBox.Show($"Traiter le transfert de {Articles.Count} articles? to {_CurrentDelegate.DelCode}",
                                       "Confirmer le transfert",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                     //  _articles ID and Quantity 

                    SortedList<int,int> TRArticles = new SortedList<int,int>(); 

                    foreach (var a in _articles)
                    {
                        TRArticles.Add(a.ArticleID, a.Quantity);
                    }

                    if(_CurrentDelegate.AddArticlesToStock(TRArticles))
                    {
                        MessageBox.Show("Transfert traité avec succès!",
                                  "Succès",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);

                        // Optional: Clear the list after successful processing
                        Articles.Clear();
                        FileInfoVisibility = Visibility.Collapsed;
                    }else
                    {
                        MessageBox.Show(" traité avec error!",
                                  "error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                    }

                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du traitement: {ex.Message}",
                                  "Erreur",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }

        private bool IsExcelFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension == ".xlsx" || extension == ".xls";
        }

        private void ProcessExcelFile(string filePath)
        {
            try
            {
                var newArticles = new ObservableCollection<clsArticle>();
                int processedCount = 0;
                int errorCount = 0;
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".xlsx")
                {
                    // Use EPPlus for .xlsx files
                    ProcessXlsxFile(filePath, newArticles, out processedCount, out errorCount);
                }
                else if (extension == ".xls")
                {
                    // Use ExcelDataReader for .xls files
                    ProcessXlsFile(filePath, newArticles, out processedCount, out errorCount);
                }
                else
                {
                    MessageBox.Show("Format de fichier non supporté. Utilisez .xlsx ou .xls",
                                  "Format incorrect",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Update the UI
                Articles.Clear();
                foreach (var article in newArticles)
                {
                    Articles.Add(article);
                }

                FileName = Path.GetFileName(filePath);
                RecordsCount = processedCount;
                FileInfoVisibility = Visibility.Visible;

                // Show summary
                ShowProcessingSummary(processedCount, errorCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la lecture du fichier Excel: {ex.Message}",
                              "Erreur",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void ProcessXlsxFile(string filePath, ObservableCollection<clsArticle> newArticles, out int processedCount, out int errorCount)
        {
            processedCount = 0;
            errorCount = 0;

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension?.Rows ?? 0;

                if (rowCount <= 1)
                {
                    MessageBox.Show("Le fichier Excel ne contient pas de données.",
                                  "Fichier vide",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Validate headers
                var headers = new string[4];
                for (int col = 1; col <= 4; col++)
                {
                    headers[col - 1] = worksheet.Cells[1, col].Text?.Trim() ?? "";
                }

                if (!ValidateHeaders(headers))
                {
                    MessageBox.Show("Format de fichier incorrect. Les en-têtes attendus sont:\n" +
                                  "Réf Article, Désignation, Unité, Quantité",
                                  "Format incorrect",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // Process data rows
                for (int row = 2; row <= rowCount; row++)
                {
                    ProcessRow(worksheet.Cells[row, 1].Text?.Trim(),
                              worksheet.Cells[row, 4].Text?.Trim(),
                              newArticles,
                              ref processedCount,
                              ref errorCount);
                }
            }
        }

        private void ProcessXlsFile(string filePath, ObservableCollection<clsArticle> newArticles, out int processedCount, out int errorCount)
        {
            processedCount = 0;
            errorCount = 0;

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });

                    if (dataSet.Tables.Count == 0)
                    {
                        MessageBox.Show("Le fichier Excel ne contient pas de données.",
                                      "Fichier vide",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);
                        return;
                    }

                    var table = dataSet.Tables[0];

                    // Validate headers
                    var headers = new string[Math.Min(4, table.Columns.Count)];
                    for (int col = 0; col < headers.Length; col++)
                    {
                        headers[col] = table.Columns[col].ColumnName?.Trim() ?? "";
                    }

                    if (!ValidateHeaders(headers))
                    {
                        MessageBox.Show("Format de fichier incorrect. Les en-têtes attendus sont:\n" +
                                      "Réf Article, Désignation, Unité, Quantité",
                                      "Format incorrect",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);
                        return;
                    }

                    // Process data rows
                    foreach (DataRow row in table.Rows)
                    {
                        string refArticle = row[0]?.ToString()?.Trim();
                        string quantiteText = row[3]?.ToString()?.Trim();

                        ProcessRow(refArticle, quantiteText, newArticles, ref processedCount, ref errorCount);
                    }
                }
            }
        }

        private void ProcessRow(string refArticle, string quantiteText, ObservableCollection<clsArticle> newArticles, ref int processedCount, ref int errorCount)
        {
            try
            {
                if (string.IsNullOrEmpty(refArticle) || string.IsNullOrEmpty(quantiteText))
                {
                    errorCount++;
                    return;
                }

                if (!int.TryParse(quantiteText, out int quantite))
                {
                    errorCount++;
                    return;
                }

                // Use the Find method to get article details
                var article = clsArticle.Find(refArticle);
                if (article != null)
                {
                    article.Quantity = quantite;
                    newArticles.Add(article);
                    processedCount++;
                }
                else
                {
                    errorCount++;
                }
            }
            catch
            {
                errorCount++;
            }
        }

        private void ShowProcessingSummary(int processedCount, int errorCount)
        {
            string message = $"Fichier traité avec succès!\n\n" +
                           $"Articles trouvés: {processedCount}\n" +
                           $"Erreurs: {errorCount}";

            if (errorCount > 0)
            {
                message += "\n\nLes erreurs peuvent être dues à:\n" +
                          "- Codes d'articles introuvables\n" +
                          "- Quantités invalides\n" +
                          "- Lignes incomplètes";
            }

            MessageBox.Show(message, "Résultat du traitement",
                          MessageBoxButton.OK,
                          errorCount > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }

        private bool ValidateHeaders(string[] headers)
        {
            var expectedHeaders = new[] { "Réf Article", "Désignation", "Unité", "Quantité" };

            for (int i = 0; i < expectedHeaders.Length; i++)
            {
                if (!headers[i].Equals(expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }

        private void UpdateFileInfo()
        {
            RecordsCount = Articles.Count;
            if (Articles.Count == 0)
            {
                FileInfoVisibility = Visibility.Collapsed;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAddArticles_Click(object sender, RoutedEventArgs e)
        {
            winArticles Add = new winArticles();
            Add.SelectedArticlesChanged += AddArticlesHandler;
            Add.Show();
            //Add.SelectedArticlesChanged -= AddArticlesHandler;
        }

        private void AddArticlesHandler(object sender,ArticlesListArgs e)
        {
            foreach(var a in e.SelectedArticles)
            {
                Articles.Add(clsArticle.Find(a.ArticleID));
            }

            ArticlesDataGrid.ItemsSource = Articles;    
        }
    }
}