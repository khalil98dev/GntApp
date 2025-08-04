

namespace DTO_s
{
    public class PeopleDTO
    {
       public int PersonID { get; set; }
       public string FirstName { get; set; }
       public string LastName { get; set; }
       public DateTime? DateOfBirth { get; set; }
       public string NationalNumber { get; set; }
       public int? CityID { get; set; }
       public string Address  { get; set; }
       public string Email  { get; set; }
       public string PicPath  { get; set; }
       public bool? Gender  { get; set; }
       public bool ?IsDeleted  { get; set; }
       public List<string>? PhoneList { get; set; }


       public PeopleDTO(int PersonID, string FirstName, string LastName, DateTime DateOfBirth,
           string NationalNumber, int CityID, string Address, string Email, string PicPath, bool Gender,
           bool IsDeleted)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.NationalNumber = NationalNumber;
            this.CityID = CityID;
            this.Address = Address;
            this.Email = Email;
            this.PicPath = PicPath;
            this.Gender = Gender;
            this.IsDeleted = IsDeleted;
        }

        public PeopleDTO()
        {
            this.PersonID = -1;
            this.FirstName = "null";
            this.LastName = "null";
            this.DateOfBirth = null;
            this.NationalNumber = "null";
            this.CityID = null;
            this.Address = "null";
            this.Email = "null";
            this.PicPath = "null";
            this.Gender = null;
            this.IsDeleted = null;
        }


    }
}
