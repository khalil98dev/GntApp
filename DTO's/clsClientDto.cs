using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DTO_s
{
    public class clsClientDto
    {
         public int ? ClientID { get; set; }
         public   int?  PersonID {  get; set; }
	     public	int ?CityID { get; set; }
         public   string CommercialNumber {  get; set; }
         public   double? Sold  {  get; set; }
         public   double ?Debt {  get; set; } 
	     public	int? Rate {  get; set; }
         public   int? CreatedByUserID {  get; set; }
         public   int ?UpdatedByUserID {  get; set; }
         public   int DelegateID {  get; set; }
         public   bool IsActive {  get; set; }

        public string Location { get; set; }

            

        //AddNewContractor 
        public clsClientDto(int?ClientID,int ?PersonID, int ?CityID, string CommercialNumber, 
            double? Sold, double ?Debt, 
            int? Rate, int? CreatedByUserID,int? UpdatedUserID,int DelegateID,string Location,bool IsActive)
        {
            this.ClientID = ClientID;
            this.PersonID = PersonID;
            this.CityID = CityID;
            this.CommercialNumber = CommercialNumber;
            this.Sold = Sold;
            this.Debt = Debt;
            this.Rate = Rate;
            this.CreatedByUserID = CreatedByUserID;
            this.UpdatedByUserID = UpdatedByUserID;
            this.DelegateID = DelegateID;   
            this.Location = Location;   
            this.IsActive = IsActive;
        }

        public clsClientDto()
        {

        }

        public record CreateClientDTO(
     
            [Required] int PersonID,
            [Required] int CityID,
            [Required] string CommercialNumber,
                       Double Sold,
                       Double Debt,
                       byte Rate, 
                       int CreatedByUserID,
                       int DelegateID,
                       string Location
        );

        public record UpdateClientDTO(int ClientID, int CityID, string CommercilaNumber, int UpdateByUserID,string Location
            ,int DelegateID
            );


        public record ClientSimpleRecordDTO(int ClientID,string FullName,
                        string Wilaya,string City,string? Phones,int DelegateID,string Location);

        public record UpdateClientSold(int ClientID,double NewSold,int UpdatedByUserID,string Location); 
        public record UpdateClientDebt(int ClientID,double NewDebt, int UpdatedByUserID, string Location); 

        public record ClientRecordDto(int ClientID,string FullName,string Willaya,string City,string AllPhones,string DelegateName,string Location);
        
        public record SalesOverViewRecord(int BillID,int ClientID,string FullName,
                DateTime BillDate,decimal TotalAmmount,decimal PaidAmmount,decimal RestAmmount
                );

    
    
    }
}
