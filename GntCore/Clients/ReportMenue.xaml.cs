using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BL_Core;
using DTO_s;
using GntCore.Bill;

namespace GntCore.Clients
{
    public partial class ReportMenue : Window
    {
        private List<clsClientDto.SalesOverViewRecord> _salesData;

        private int _ClientID {  get; set; }

        public ReportMenue()
        {
            InitializeComponent();
            InitializeWindow();
        }


     
        // Constructor with client ID parameter
        public ReportMenue(int clientId) : this()
        {
            this._ClientID = clientId;
            txtClientId.Text = clientId.ToString();
            LoadSalesData();
        }

        private void InitializeWindow()
        {
            _salesData = new List<clsClientDto.SalesOverViewRecord>();
            UpdateStatusBar("Ready");
        }

        private void btnLoadData_Click(object sender, RoutedEventArgs e)
        {
            LoadSalesData();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSalesData();
        }

        private void LoadSalesData()
        {
            try
            {
                // Validate client ID input
                if (!int.TryParse(txtClientId.Text.Trim(), out int clientId) || clientId <= 0)
                {
                    MessageBox.Show("Please enter a valid Client ID.", "Invalid Input",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtClientId.Focus();
                    return;
                }

                UpdateStatusBar("Loading data...");

                // Create instance of BL_Layer clsClient
                var client = new clsClient();
                client.ClientID = clientId;

                // Retrieve sales overview data
                _salesData = client.SalesOverView();

                if (_salesData != null && _salesData.Any())
                {
                    // Bind data to DataGrid
                    dgSalesOverview.ItemsSource = _salesData;

                    // Update status
                    UpdateStatusBar($"Data loaded successfully for Client ID: {clientId}");
                    UpdateRecordCount(_salesData.Count);

                    // Calculate and display summary
                    DisplaySummary();
                }
                else
                {
                    dgSalesOverview.ItemsSource = null;
                    UpdateStatusBar($"No data found for Client ID: {clientId}");
                    UpdateRecordCount(0);

                    MessageBox.Show($"No sales records found for Client ID: {clientId}",
                                  "No Data", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatusBar("Error loading data");
                UpdateRecordCount(0);

                MessageBox.Show($"Error loading sales data: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplaySummary()
        {
            if (_salesData != null && _salesData.Any())
            {
                var totalAmount = _salesData.Sum(x => x.TotalAmmount);
                var totalPaid = _salesData.Sum(x => x.PaidAmmount);
                var totalRest = _salesData.Sum(x => x.RestAmmount);

                var summaryMessage = $"Summary - Total: {totalAmount:C}, Paid: {totalPaid:C}, Outstanding: {totalRest:C}";

                MessageBox.Show(summaryMessage, "Sales Summary",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void UpdateStatusBar(string message)
        {
            txtStatus.Text = message;
        }

        private void UpdateRecordCount(int count)
        {
            txtRecordCount.Text = $"Records: {count}";
        }

        // Method to export data (optional)
        private void ExportToCSV()
        {
            try
            {
                if (_salesData == null || !_salesData.Any())
                {
                    MessageBox.Show("No data to export.", "Export",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    DefaultExt = "csv",
                    FileName = $"SalesOverview_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    var csv = string.Join(Environment.NewLine,
                        new[] { "BillID,ClientID,FullName,BillDate,TotalAmount,PaidAmount,RestAmount" }
                        .Concat(_salesData.Select(x =>
                            $"{x.BillID},{x.ClientID},\"{x.FullName}\",{x.BillDate:yyyy-MM-dd},{x.TotalAmmount},{x.PaidAmmount},{x.RestAmmount}")));

                    System.IO.File.WriteAllText(saveFileDialog.FileName, csv);

                    MessageBox.Show("Data exported successfully!", "Export Complete",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            ExportToCSV();
        }

        private void btnShowBill_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dgSalesOverview.SelectedItem;

            if (selectedItem is clsClientDto.SalesOverViewRecord record) 
            {

                winBillManager BillInfo = new winBillManager(record.ClientID);
                BillInfo.ShowDialog();  

            }
        }
    }

    // Sales Overview Record definition (if not already defined elsewhere)


   
}