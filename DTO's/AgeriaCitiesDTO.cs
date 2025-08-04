using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_s
{
    public class AgeriaCitiesDTO
    {
        public int id { get; set; } 
        public int DelegateID { get; set; } 
        public string ComuneName { get; set; }
        public string DairaName { get; set; }
        public string WilayaCode { get; set; }
        public string WilayaName { get; set; }


        public AgeriaCitiesDTO (int ID,int DelegateID,string ComuneName,string DairaName,
            string WilayaCode,string WilayaName)
        {
            this.id = ID;
            this.DelegateID = DelegateID;
            this.ComuneName = ComuneName;
            this.DairaName = DairaName;
            this.WilayaName = WilayaCode;
            this.WilayaName = WilayaName;
        }





    }
}
