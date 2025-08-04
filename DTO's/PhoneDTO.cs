using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_s
{
    public class PhoneDTO
    {
        public PhoneDTO() {

            PhoneID = -1;
            PersonID = -1;
            PhoneNumber = "";
            ProviderName = "";
            ProviderCode = "";
        }

        public int PhoneID { get; set; }
        public int PersonID { get; set; }
        
        public string PhoneNumber { get; set; }

        public string ProviderName { get; set; }

        public string ProviderCode { get; set; }

        public PhoneDTO(int phoneID, int personID, string phoneNumber, string providerName, string providerCode)
        {
            PhoneID = phoneID;
            PersonID = personID;
            PhoneNumber = phoneNumber;
            ProviderName = providerName;
            ProviderCode = providerCode;
        }
    }
}
