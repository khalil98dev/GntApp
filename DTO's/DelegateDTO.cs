using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_s
{
    public class DelegateDTO
    {

        public int DelegateID { get; set; }
        public int EmployeeID { get; set; }
        public string DelCode { get; set; }

        public int DelegateLocationID { get; set; } 

        public bool IsActive { get; set; }

        public record AddNewDelegateDTO(int EmployeeID, string DelCode);
        public record UpdateDelegateDTO(int DelegateID, string DelCode);

        public record DelegateInformationsDTO(int DelegateID,string DelegateCode,string Status,
            string FullName,string Manager,int StckLocationID);

        public DelegateDTO(int DelegateID, int EmployeeID, string DelCode,bool IsActive,int DelegateLocationID)
        {
            this.DelegateID = DelegateID;   
            this.EmployeeID = EmployeeID;
            this.DelCode = DelCode;
            this.IsActive = IsActive;
            this.DelegateLocationID = DelegateLocationID;
        }


    }
}
