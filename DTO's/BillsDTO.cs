namespace DTO_s
{
    public class BillsDTO
    {
        public int BillID { get; set; }

        public int OrderID { get; set; }
        public DateTime BillDate { get; set; }
        public double TotalAmmount { get; set; }
        public short BillType { get; set; }

  
        public short Status { get; set; }

       
        public double PaidAmmount { get; set; }
        public double RestAmmount { get; set; }

        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }

        public int UpdatedByUserID { get; set; }

        public List<OrderArticleType> ArticlesList {get;set;}

        public BillsDTO()
        {

        }
        public BillsDTO(
            int BillID, int OrderID, DateTime BillDate, double TotalAmmount,
            short BillType, short Status, double PaidAmmount,
            double RestAmmount, string Notes,
            int CteatedByUserID, int UpdatedByUserID)
        {
            this.BillID = BillID;
            this.OrderID = OrderID;
            this.BillDate = BillDate;
            this.TotalAmmount = TotalAmmount;
            this.PaidAmmount = PaidAmmount;
            this.RestAmmount = RestAmmount;
            this.BillType = BillType;
            this.Status = Status;
            this.Notes = Notes;
            this.CreatedByUserID = CteatedByUserID;
            this.UpdatedByUserID = UpdatedByUserID;
           
        }
       


        public record OrderArticleType (int ArticleID,int Quantity,double unitPrice,
            decimal Discount,double TTCPrice);
        
        public record CreateBillDTO(short BillType,  double PaidAmmount, double RestAmmount, string Notes,
            int CreatedByUserID,int ClientID,int DelegateID,
            int StoreID,List<OrderArticleType> ListArticles);

        //BillID	BilLType	Status	PaidAmmount	RestAmmount	Notes	ClientName	DelegateName

        public record BillInfoDTO(int BillID,DateTime BillDate,string BillType,string Status,double PaidAmmount,
            double RestAmmount,double TotalAmmount, string Notes,
            string ClientName,string DelegateName);

        public record UpdateBillDTO(int BillID, 
           short BillType, short Status, double PaidAmmount, double RestAmmount, string Notes,
           int UpdatedByUserID,List<OrderArticleType> ListArticles);

        //BillID ClientID    ClientName DelegateID  IssuedDate

        public record BillHistory(int BillID,int ClientID,string ClientName,int DelegateID,DateTime IssueDate); 


    }
}
