using DAL_Core;
using DTO_s;
using static DTO_s.PersonRecordDto;

namespace BL_Core
{
    public class clsPerosn
    {
        public enum eMode { eAddnewPerson=0,eUpdatePerson=1}
        public eMode Mode { get; set; }
        public clsPhone Phone { get; set; }

        public string FullName 
        { 
            get
            {
                return PeopleDTO.FirstName + " " + PeopleDTO.LastName;
            } 
        }
       
        public  clsPerosn(PeopleDTO PersonInformations)
        {
            this.Mode = eMode.eUpdatePerson;
            this.PeopleDTO = PersonInformations;
            this.PeopleDTO.PhoneList = clsPhone.GetPhoneListStringsByPersonID(PersonID);

        }

        public clsPerosn()
        {
            this.Mode = eMode.eAddnewPerson;
            this.PeopleDTO = new PeopleDTO();
        }

        public PeopleDTO PeopleDTO { get; set; }

        public int PersonID { get
            {
                return this.PeopleDTO.PersonID;
            }
        }

        public List<clsPhone> PhoneList
        {
            get
            {
                return clsPhone.GetPhoneListByPersonID(PersonID);
            }

            set { this.PhoneList = value; } 
        }



        public bool AddnewPerson()
        {
            return clsPeopleData.AddNewPersonWithMultiplePhones(this.PeopleDTO,PeopleDTO.PhoneList) !=-1;
        }

        public bool UpdatePerson()
        {
            return clsPeopleData.UpdatePersonWithMultiPhones(this.PeopleDTO, PeopleDTO.PhoneList);
        }

        static public bool DeletePerson(int PersonID)
        {
            return clsPeopleData.DeletePerson(PersonID);
        }
        static public List<clsPerosn> GetAllPeople()
        {
            List<clsPerosn> AllPeople = new List<clsPerosn>();
            clsPeopleData.GetAllPeople().ForEach(P => AllPeople.Add(new clsPerosn(P))); 
            return AllPeople;
        }

       static public List<PeopleDTO> GetAllPeopleDTOs()
        {
            return clsPeopleData.GetAllPeople();
           
        }

        static public List<PersonRecordDto> GetPeopleRecords()
        {
            return clsPeopleData.GetPeopleRecords();

        }

        static public PersonInfoDTO PersonInformations(int PersonID)
        {
            return clsPeopleData.GetPeopleInformationsByID(PersonID);   
        }

        static public clsPerosn Find(int PersonID)
        {
            PeopleDTO FoundPerson = new PeopleDTO();
            FoundPerson = clsPeopleData.GetPersonInformationByPersonID(PersonID);

            if (FoundPerson != null)
            {
                return new clsPerosn(FoundPerson);
            }
            else
                return null; 
        }

        static public clsPerosn Find(string NationalNumber)
        {
            PeopleDTO FoundPerson = new PeopleDTO();
            FoundPerson = clsPeopleData.GetPersonInformationByNationalNumber(NationalNumber);

            if (FoundPerson != null)
            {
                return new clsPerosn(FoundPerson);
            }
            else
                return null;
        }

        static public clsPerosn FindByFullName(string FullName)
        {
            PeopleDTO FoundPerson = new PeopleDTO();
            FoundPerson = clsPeopleData.GetPersonInformationByFullName(FullName);

            if (FoundPerson != null)
            {
                return new clsPerosn(FoundPerson);
            }
            else
                return null;
        }


        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eUpdatePerson:
                    {
                        return UpdatePerson();
                    }
                  
                case eMode.eAddnewPerson:

                    if (AddnewPerson())
                    {
                        this.Mode = eMode.eUpdatePerson;
                        return true;
                    }
                    else
                        return false; 

                    default: return false;
            }
        }

        static public int GetCityCode(string CityName)
        {
            return clsCity.GetCityIDBy(CityName);
        }

    }
}
