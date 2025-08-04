using System.Collections.Specialized;
using System.ComponentModel;
using DAL_Core;
using DTO_s;

namespace BL_Core
{
    public class clsBill : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
                     => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public enum eMode { eAddNewBill = 0, eUpdateBill = 1 }
        public enum eStatus { ePending=1, eConfirmed = 2,eCanceled =3}
        private eStatus _status { get; set; }
        public eStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }
        public eMode Mode { get; set; }
        public int BillID { get; set; }

        public int OrderID { get; set; }
        public DateTime BillDate { get; set; }
        public double TotalAmmount { get; set; }
        public short BillType { get; set; }
        public string BillTypeText { get; set; }
        public int ClientID { get; set; }
        public int DelegateID { get; set; } 
        public double PaidAmmount { get; set; }
        public double RestAmmount { get; set; }

        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }

        public int StoreID { get; set; }

        public clsOrder OrderInformations
        {
            get
            {
                return clsOrder.Find(OrderID);
            }
        }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case eStatus.ePending:
                        return "Pending";
                    case eStatus.eConfirmed:
                        return "Confirmed";
                    case eStatus.eCanceled:
                        return "Cancelled";
                    default:
                        return "Unknow";
                }
            }
        }

        public clsClient ClientInfo
        {
            get
            {
                return clsClient.Find(OrderInformations.ClientID);
            }
        }

        public clsDelegate DelegateInfo
        {
            get
            {
                return clsDelegate.Find(OrderInformations.DelegateID);
            }
        }

        public string DelegateName
        {
            get
            {
                return DelegateInfo.EmployeeInformations.PersonInformations.FullName;
            }
        }

        public string ClientName
        {
            get
            {
                return ClientInfo.PersonInformations.FullName;
            }
        }

        public List<clsOrderArticle> ArticleList
        {
            get
            {
                return clsOrderArticle.GetArticlesByOrderID(OrderID);   
            }
        }

        public List<BillsDTO.OrderArticleType> CurrentList { get; set; }


        public clsBill(int BillID, int OrderID, DateTime BillDate, double TotalAmmount,
            short BillType, short Status, double PaidAmmount, double RestAmmount, string Notes,
            int CreatedByUserID, int UpdatedByUserID)
        {
            this.BillID = BillID;
            this.OrderID = OrderID;
            this.BillDate = BillDate;
            this.TotalAmmount = TotalAmmount;
            this.PaidAmmount = PaidAmmount;
            this.RestAmmount = RestAmmount;  
            this.BillType = BillType;
            this.Status = (eStatus)Status;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            this.UpdatedByUserID = UpdatedByUserID;
            Mode = eMode.eUpdateBill;
   
        }

        public clsBill(BillsDTO Bill)
        {
            this.BillID = Bill.BillID;
            this.OrderID = Bill.OrderID;
            this.BillDate = Bill.BillDate;
            this.TotalAmmount = Bill.TotalAmmount;
            this.PaidAmmount = Bill.PaidAmmount;
            this.RestAmmount = Bill.RestAmmount;
            this.BillType = Bill.BillType;
            this.Status = (eStatus)Bill.Status;
            this.Notes = Bill.Notes;
            this.CreatedByUserID = Bill.CreatedByUserID;
            this.UpdatedByUserID = Bill.UpdatedByUserID;
            Mode = eMode.eUpdateBill;
           

        }

        public clsBill()
        {
            this.BillID = -1;
            this.OrderID = -1;
            this.BillDate = DateTime.Now;
            this.TotalAmmount = -1;
            this.BillType = -1;
            this.Status = 0;
            this.Notes = string.Empty;
            this.CreatedByUserID = -1;
            this.UpdatedByUserID = -1;
            Mode = eMode.eAddNewBill;
        }


       
        private bool _AddNewBill()
        {

            //Delegate
            clsDelegate CurrentDel = clsDelegate.Find(DelegateID);
            if (CurrentDel == null) { 
                 throw new Exception("Delegate not exists"); 
            }

            if(CurrentDel.IsStockEmpty())
            {
                throw new Exception("Delegate Stock empty!");
            }

            
            return (this.BillID = clsBillData.AddNewBill(new BillsDTO.CreateBillDTO(BillType,
                 PaidAmmount, RestAmmount, Notes, CreatedByUserID,ClientID,DelegateID,StoreID ,CurrentList))) != -1;
        }

        private bool _UpdateBill()
        {
            return clsBillData.UpdateBill(new BillsDTO.UpdateBillDTO(BillID, 
                BillType, (short)Status, PaidAmmount, RestAmmount, Notes, UpdatedByUserID,CurrentList));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eUpdateBill:
                    return _UpdateBill();
                case eMode.eAddNewBill:
                    if (_AddNewBill())
                    {
                        Mode = eMode.eUpdateBill;
                        return true;
                    }
                    else return false;

            }

            return false;
        }

        public static clsBill Find(int BillID)
        {
            BillsDTO billDTO = clsBillData.GetBillByID(BillID);
            if (billDTO.BillID == null || billDTO.BillID ==0)
                return null;
            else
                return new clsBill(billDTO);
        }

        static public async Task< List<BillsDTO.BillInfoDTO>> GetAllBillsAsync()
        {
           return await clsBillData.GetAllBills();   
        }

        static public bool Delete(int BillID)
        {
            return clsBillData.DeleteBill(BillID);
        }

        static public async Task< BillsDTO.BillInfoDTO> GetBillInformationByBillID(int BillID)
        {
            return await clsBillData.GetBillHeaderInformationsByID(BillID) ;     
        }

        static public List<BillsDTO.BillHistory> GetBillsHistoryByDelegateID(int DelegateID)
        {
            return clsBillData.GetBillsHistoryByDelegateID(DelegateID);
        }

        public bool ConfirmBill()
        {
            return clsBillData.ConfirmBill(BillID);
        }


        public bool Cancel()
        {
          return  clsBillData.CancellBill(BillID);
        }






    }
}
