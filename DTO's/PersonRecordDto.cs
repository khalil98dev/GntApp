using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_s
{
    public class PersonRecordDto
    {

        public int PersonID { get; set; }
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string City { get; set; }
        public string Wilaya { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PicPath { get; set; }
        public bool? Gender { get; set; }

        public PersonRecordDto(int PersonID, string FullName, DateTime DateOfBirth,
           string Wilaya, string City,string Address, string Email, string PicPath, bool Gender)
        {
            this.PersonID = PersonID;
            this.FullName = FullName;
            this.DateOfBirth = DateOfBirth;
            this.City = City;
            this.Wilaya = Wilaya;
            this.Address = Address;
            this.Email = Email;
            this.PicPath = PicPath;
            this.Gender = Gender;
        }

        public record PersonInfoDTO(int PersonID, string FullName, DateTime DateOfBirth,
          string Wilaya, string City, string Address, string Email, string PicPath, string Gender);
    }
}
