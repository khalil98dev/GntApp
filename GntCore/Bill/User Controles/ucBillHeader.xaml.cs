using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BL_Core;
using static DTO_s.BillsDTO;

namespace GntCore.Bill.User_Controles
{
    public partial class ucBillHeader : UserControl, INotifyPropertyChanged
    {
        private bool _isLoading;
        private BillInfoDTO _currentBillInfo;

        public ucBillHeader()
        {
            InitializeComponent();
            DataContext = this;
        }

        #region Properties

        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
                UpdateLoadingState();
            }
        }

        public BillInfoDTO CurrentBillInfo
        {
            get { return _currentBillInfo; }
            private set
            {
                _currentBillInfo = value;
                OnPropertyChanged(nameof(CurrentBillInfo));
            }
        }

        #endregion

        #region Dependency Properties

        public static readonly DependencyProperty BillIDProperty =
            DependencyProperty.Register("BillID", typeof(int), typeof(ucBillHeader),
                new PropertyMetadata(0, OnBillDataChanged));

        public static readonly DependencyProperty BillDateProperty =
            DependencyProperty.Register("BillDate", typeof(DateTime), typeof(ucBillHeader),
                new PropertyMetadata(DateTime.Now, OnBillDataChanged));

        public static readonly DependencyProperty BillTypeProperty =
            DependencyProperty.Register("BillType", typeof(string), typeof(ucBillHeader),
                new PropertyMetadata(string.Empty, OnBillDataChanged));

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register("Status", typeof(string), typeof(ucBillHeader),
                new PropertyMetadata(string.Empty, OnStatusChanged));

        public static readonly DependencyProperty PaidAmmountProperty =
            DependencyProperty.Register("PaidAmmount", typeof(double), typeof(ucBillHeader),
                new PropertyMetadata(0.0, OnAmountChanged));

        public static readonly DependencyProperty RestAmmountProperty =
            DependencyProperty.Register("RestAmmount", typeof(double), typeof(ucBillHeader),
                new PropertyMetadata(0.0, OnAmountChanged));

        public static readonly DependencyProperty TotalAmmountProperty =
            DependencyProperty.Register("TotalAmmount", typeof(double), typeof(ucBillHeader),
                new PropertyMetadata(0.0, OnAmountChanged));

        public static readonly DependencyProperty NotesProperty =
            DependencyProperty.Register("Notes", typeof(string), typeof(ucBillHeader),
                new PropertyMetadata(string.Empty, OnBillDataChanged));

        public static readonly DependencyProperty ClientNameProperty =
            DependencyProperty.Register("ClientName", typeof(string), typeof(ucBillHeader),
                new PropertyMetadata(string.Empty, OnBillDataChanged));

        public static readonly DependencyProperty DelegateNameProperty =
            DependencyProperty.Register("DelegateName", typeof(string), typeof(ucBillHeader),
                new PropertyMetadata(string.Empty, OnBillDataChanged));

        #endregion

        #region Properties

        public int BillID
        {
            get { return (int)GetValue(BillIDProperty); }
            set { 
                SetValue(BillIDProperty, value); 
            }
        }

        public DateTime BillDate
        {
            get { return (DateTime)GetValue(BillDateProperty); }
            set { SetValue(BillDateProperty, value); }
        }

        public string BillType
        {
            get { return (string)GetValue(BillTypeProperty); }
            set { SetValue(BillTypeProperty, value); }
        }

        public string Status
        {
            get { return (string)GetValue(StatusProperty); }
            set { SetValue(StatusProperty, value); }
        }

        public double PaidAmmount
        {
            get { return (double)GetValue(PaidAmmountProperty); }
            set { SetValue(PaidAmmountProperty, value); }
        }

        public double RestAmmount
        {
            get { return (double)GetValue(RestAmmountProperty); }
            set { SetValue(RestAmmountProperty, value); }
        }

        public double TotalAmmount
        {
            get { return (double)GetValue(TotalAmmountProperty); }
            set { SetValue(TotalAmmountProperty, value); }
        }

        public string Notes
        {
            get { return (string)GetValue(NotesProperty); }
            set { SetValue(NotesProperty, value); }
        }

        public string ClientName
        {
            get { return (string)GetValue(ClientNameProperty); }
            set { SetValue(ClientNameProperty, value); }
        }

        public string DelegateName
        {
            get { return (string)GetValue(DelegateNameProperty); }
            set { SetValue(DelegateNameProperty, value); }
        }

        #endregion

        #region Event Handlers

        private static void OnBillDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ucBillHeader control)
            {
                control.OnPropertyChanged(e.Property.Name);
            }
        }

        private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ucBillHeader control)
            {
                control.UpdateStatusAppearance();
                control.OnPropertyChanged("Status");
            }
        }

        private static void OnAmountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ucBillHeader control)
            {
                control.UpdatePaymentProgress();
                control.OnPropertyChanged(e.Property.Name);
            }
        }

        #endregion

        #region Private Methods

        private void UpdateStatusAppearance()
        {
            if (StatusBorder == null || StatusText == null) return;

            switch (Status?.ToLower())
            {
                case "paid":
                case "completed":
                    StatusBorder.Background = new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Green
                    StatusText.Foreground = Brushes.White;
                    break;
                case "pending":
                case "in progress":
                    StatusBorder.Background = new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Yellow
                    StatusText.Foreground = Brushes.White;
                    break;
                case "overdue":
                case "cancelled":
                    StatusBorder.Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Red
                    StatusText.Foreground = Brushes.White;
                    break;
                case "draft":
                    StatusBorder.Background = new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Gray
                    StatusText.Foreground = Brushes.White;
                    break;
                default:
                    StatusBorder.Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Blue
                    StatusText.Foreground = Brushes.White;
                    break;
            }
        }

        private void UpdatePaymentProgress()
        {
            if (PaymentProgress == null || ProgressText == null) return;

            if (TotalAmmount > 0)
            {
                double progressValue = (PaidAmmount / TotalAmmount) * 100;
                PaymentProgress.Value = Math.Min(progressValue, 100);
                ProgressText.Text = $"{progressValue:F1}% Paid";

                // Update progress bar color based on completion
                if (progressValue >= 100)
                {
                    PaymentProgress.Foreground = new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Green
                }
                else if (progressValue >= 50)
                {
                    PaymentProgress.Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Blue
                }
                else if (progressValue >= 25)
                {
                    PaymentProgress.Foreground = new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Yellow
                }
                else
                {
                    PaymentProgress.Foreground = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Red
                }
            }
            else
            {
                PaymentProgress.Value = 0;
                ProgressText.Text = "0% Paid";
            }
        }

        #endregion

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            // Update UI elements when properties change
            if (propertyName == "Status")
                UpdateStatusAppearance();
            else if (propertyName.Contains("Amount") || propertyName.Contains("Ammount"))
                UpdatePaymentProgress();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Loads bill information from the database using the Business Logic layer
        /// </summary>
        /// <param name="billId">The Bill ID to retrieve</param>
        /// <returns>True if successful, False if failed</returns>
        public async Task<bool> LoadBillInformationAsync(int billId)
        {
            try
            {
                IsLoading = true;

                // Call the Business Logic layer to get bill information
                var billInfo =  await clsBill.GetBillInformationByBillID(billId);

                if (billInfo != null)
                {
                    CurrentBillInfo = billInfo;
                    UpdateBillHeaderFromDTO(billInfo);
                    return true;
                }
                else
                {
                    // Handle case where bill is not found
                    ClearBillHeader();
                    MessageBox.Show($"Bill with ID {billId} not found.", "Bill Not Found",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Handle any errors during data retrieval
                MessageBox.Show($"Error loading bill information: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ClearBillHeader();
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Synchronous version of LoadBillInformation
        /// </summary>
        /// <param name="billId">The Bill ID to retrieve</param>
        /// <returns>True if successful, False if failed</returns>
        
        public   async Task<bool> LoadBillInformation(int billId)
        {
            try
            {
                IsLoading = true;

                // Call the Business Logic layer to get bill information
                var billInfo = await clsBill.GetBillInformationByBillID(billId);

                if (billInfo != null)
                {
                    CurrentBillInfo = billInfo;
                    UpdateBillHeaderFromDTO(billInfo);
                    return true;
                }
                else
                {
                    // Handle case where bill is not found
                    ClearBillHeader();
                    MessageBox.Show($"Bill with ID {billId} not found.", "Bill Not Found",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Handle any errors during data retrieval
                MessageBox.Show($"Error loading bill information: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ClearBillHeader();
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Refreshes the current bill information from the database
        /// </summary>
        public  void RefreshBillInformationAsync()
        {
            if (CurrentBillInfo != null && CurrentBillInfo.BillID > 0)
            {
                 LoadBillInformationAsync(CurrentBillInfo.BillID);
            }
        }

        /// <summary>
        /// Updates the UserControl properties from the BillInfoDTO object
        /// </summary>
        /// <param name="billInfo">The BillInfoDTO object containing bill information</param>
        private void UpdateBillHeaderFromDTO(BillInfoDTO billInfo)
        {
            if (billInfo == null) return;

            BillID = billInfo.BillID;
            BillDate = billInfo.BillDate;
            BillType = billInfo.BillType ?? string.Empty;
            Status = billInfo.Status ?? string.Empty;
            PaidAmmount = billInfo.PaidAmmount;
            RestAmmount = billInfo.RestAmmount;
            TotalAmmount = billInfo.TotalAmmount;
            Notes = billInfo.Notes ?? string.Empty;
            ClientName = billInfo.ClientName ?? string.Empty;
            DelegateName = billInfo.DelegateName ?? string.Empty;
        }

        /// <summary>
        /// Updates all bill header information at once
        /// </summary>
        public void UpdateBillHeader(int billId, DateTime billDate, string billType, string status,
            double paidAmount, double restAmount, double totalAmount, string notes,
            string clientName, string delegateName)
        {
            BillID = billId;
            BillDate = billDate;
            BillType = billType;
            Status = status;
            PaidAmmount = paidAmount;
            RestAmmount = restAmount;
            TotalAmmount = totalAmount;
            Notes = notes;
            ClientName = clientName;
            DelegateName = delegateName;
        }

        /// <summary>
        /// Clears all bill header information
        /// </summary>
        public void ClearBillHeader()
        {
            BillID = 0;
            BillDate = DateTime.Now;
            BillType = string.Empty;
            Status = string.Empty;
            PaidAmmount = 0;
            RestAmmount = 0;
            TotalAmmount = 0;
            Notes = string.Empty;
            ClientName = string.Empty;
            DelegateName = string.Empty;
            CurrentBillInfo = null;
        }

        /// <summary>
        /// Updates the loading state UI
        /// </summary>
        private void UpdateLoadingState()
        {
            // You can add loading indicators here if needed
            // For example, show/hide a loading spinner or disable controls
            this.IsEnabled = !IsLoading;

            if (IsLoading)
            {
                this.Cursor = System.Windows.Input.Cursors.Wait;
            }
            else
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        #endregion
    }
}