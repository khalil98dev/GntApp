using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using DAL_Core;
using System.IO.Pipes;
namespace BL_Core
{
    public class clsPhone
    {
        public PhoneDTO PhoneDTO { get; set; }

        public enum eMode
        {
            eAddnew=0, 
            eUpdate=1,
        }

        public eMode Mode { get; set; } 

        public clsPhone() 
        {
            PhoneDTO = new PhoneDTO();
            Mode = eMode.eAddnew;   
        }

        public clsPhone(int PersonID,string PhoneNumber)
        {
            PhoneDTO = new PhoneDTO(-1,PersonID,PhoneNumber,string.Empty,string.Empty);
            Mode = eMode.eAddnew;
        }

        public clsPhone(PhoneDTO PhoneDto)
        {
           this.PhoneDTO = PhoneDto;
           Mode = eMode.eUpdate;    
        }

        private bool AddPhone()
        {
            return (PhoneDTO.PhoneID =clsPhoneData.AddNewPhone(PhoneDTO.PersonID, PhoneDTO.PhoneNumber)) != -1;
        }

        private bool Update()
        {
            return clsPhoneData.UpdatePhone(PhoneDTO.PhoneID, PhoneDTO.PhoneNumber);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddnew:
                    if (AddPhone())
                    {
                        Mode = eMode.eUpdate;
                        return true;
                    }
                    else
                        return false;
                case eMode.eUpdate:
                    return Update();
            }

            return false;
        }

        static public PhoneDTO Find(int PhoneID)
        {
            return clsPhoneData.GetPhoneByID(PhoneID);  
        }

        static public List<PhoneDTO> FindPersonPhones(int PersonID)
        {
            return clsPhoneData.GetPhoneListByPersonID(PersonID);
        }

        static public List<clsPhone> GetPhoneListByPersonID(int PersonID)
        {
            List<clsPhone>  PhoneList = new List<clsPhone>();
            clsPhoneData.GetPhoneListByPersonID(PersonID).ForEach(P => PhoneList.Add(new clsPhone(P)));

            return PhoneList;

        }

        static public List<string> GetPhoneListStringsByPersonID(int PersonID)
        {
           List<string> StringPhones = new List<string>();  
            clsPhoneData.GetPhoneListByPersonID(PersonID).ForEach(P => StringPhones.Add(P.PhoneNumber));

            return StringPhones;

        }

    }
}
