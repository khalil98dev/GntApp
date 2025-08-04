using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using DTO_s;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Hosting;
using static DTO_s.DelegateDTO;

namespace BL_Core
{
    public class clsDelegate 
    {
        public enum eMode { eAddnewDelegate = 0, eUpdateDelegate = 1 }
        public eMode Mode { get; set; }
        public int DelegateID { get; set; }
        public int EmployeeID { get; set; }
        public string DelCode { get; set; }
        
        public int DelegateStockLocationID { get; set; }

        public clsStockLocation StockLocation
        {
            get
            {
                return clsStockLocation.Find(DelegateStockLocationID);
            }
        }

        public string FullName
        {
            get
            {
               return PersonInformations.FullName;
            }
        }

        public bool IsActive { get; set; }

        public string Status {
            get;set;
        
        }


        public clsDelegate(int DelegateID,int EmployeeID,string DelCode,int DelegateLocationID) { 
            this.DelegateID = DelegateID;
            this.EmployeeID = EmployeeID;
            this.DelCode = DelCode;
            this.DelegateStockLocationID = DelegateLocationID;  
            Mode = eMode.eUpdateDelegate;
        }

        public clsDelegate(int DelegateID,  string DelCode, int DelegateLocationID,string Status)
        {
            this.DelegateID = DelegateID;
            this.DelCode = DelCode;
            this.DelegateStockLocationID = DelegateLocationID;
            this.Status = Status;
            Mode = eMode.eUpdateDelegate;
        }
        public clsDelegate()
        {
            this.DelegateID = -1;
            this.EmployeeID = -1;
            this.DelCode = "";
            this.DelegateStockLocationID = -1;
            Mode = eMode.eAddnewDelegate;
        }
        public clsPerosn PersonInformations
        {
            get
            {
                return new clsPerosn(_FindPerson());
            }
        }

        public clsEmployee EmployeeInformations
        {
            get
            {
                return clsEmployee.Find(EmployeeID);    
            }
        }
        private bool AddNewDelegate()
        {
            return (this.DelegateID = clsDelegateData.AddNewDelegate(new DelegateDTO.AddNewDelegateDTO(EmployeeID, DelCode))) != -1;
            
        }

        private bool UpdateDelegate()
        {
            return clsDelegateData.UpdateDelegate(new DelegateDTO.UpdateDelegateDTO(DelegateID, DelCode));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddnewDelegate:
                    if (AddNewDelegate())
                    {
                        if (_CreateStockLocation())
                        {
                            Mode = eMode.eUpdateDelegate;
                            return true;
                        }
                        else
                            return false;    
                    }
                    else return false;
                   
                case eMode.eUpdateDelegate:
                    return UpdateDelegate();
                   
                default:
                    return false;
            }
        }

        static public List<DelegateInformationsDTO> GetAllDelegatesInfrmations() 
        { 
            return clsDelegateData.GetAllDelegates();
        }

        static public List<clsDelegate> GetAllDelegates()
        {
            var List =  clsDelegateData.GetAllDelegates();

            List<clsDelegate> DelegateList = new List<clsDelegate>();
            List.ForEach(a =>
            {
                DelegateList.Add(
                    new clsDelegate(a.DelegateID, a.DelegateCode, a.StckLocationID,a.Status));
            });

            return DelegateList;
        }

        static public DelegateInformationsDTO GetDelegateInformations(int DelegateID)
        {
            return clsDelegateData.GetDelegateInformations(DelegateID);
        }

        static public DelegateDTO GetDelegateByID(int DelegateID)
        {
            return clsDelegateData.GetDelegateByID(DelegateID);
        }

        static public clsDelegate Find(int DelegateID)
        {
            DelegateDTO DelegateDto = clsDelegateData.GetDelegateByID(DelegateID);

            if (DelegateDto!=null)
            {
                return new clsDelegate(DelegateID, DelegateDto.EmployeeID,DelegateDto.DelCode, DelegateDto.DelegateLocationID);
            }
            else return null;
        }

        public static bool ActivateDelegate(int DelegateID)
        {
            return clsDelegateData.ActivateDelegate(DelegateID); 
        }

        public bool ActivateDelegate()
        {
            return ActivateDelegate(DelegateID);
        }

        public static bool DeactivateDelegate(int DelegateID)
        {
            return clsDelegateData.DeactivateDelegate(DelegateID);
        }

        public bool DeactivateDelegate()
        {
            return DeactivateDelegate(DelegateID);
        }

        public static bool Delete(int DelegateID)
        {
            return clsDelegateData.DeleteDelegate(DelegateID);
        }

        public bool Delete()
        {
            return Delete(DelegateID);
        }

        private PeopleDTO _FindPerson()
        {
            return clsDelegateData.GetPersonByDelegateID(DelegateID);
        }
       
       static public DelegateDTO GetDelegateByPersonID(int PersonID)
        {
            return clsDelegateData.GetDelegateByPersonID(PersonID); 
        }

       static public List<BillsDTO.BillHistory> GetBillsHistoryByDelegateID(int DelegateID)
        {
            return clsBill.GetBillsHistoryByDelegateID(DelegateID); 
        }

        public List<BillsDTO.BillHistory> GetBillsHistory()
        {
            return clsBill.GetBillsHistoryByDelegateID(DelegateID);
        }

        private bool _CreateStockLocation()
        {
            string Description = this.PersonInformations.FullName + "Stock location";
            string StockName = this.DelCode + "_STK";
            byte LocationType = 1; // Delegate = 1 ; 

            clsStockLocation newDelStock = new clsStockLocation
            {
                LocationType = LocationType,
                Description = Description,
                CreatedByUserID = EmployeeInformations.CreatedByUserID,
                Name = StockName
            };

            if (!newDelStock.Save()) { 
                return false;   
            }

            DelegateStockLocationID = newDelStock.LocationID;
            return true;

        }

        public List<ArticlesDTO.ArticlesListDTO> StockBalance()
        {
            return StockLocation.ArticlesList;
        }

        public bool IsStockEmpty()
        {
            return StockLocation.ArticlesList.Count < 1;
        }

        public bool AddArticlesToStock(SortedList<int,int> Articles)
        {
            return clsStockBalance.AddToStock(this.DelegateStockLocationID, Articles);
        }

        static public int GetDelegateIDByDelegateCode(string delegateCode)
        {
            return clsDelegateData.GetDelegateIDByDelegateCode(delegateCode);
        }

       
    }
}
