using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s.Auth;


namespace BL_Core
{
    public class clsUsers 
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public int PersonID { get; set; }

        public string Email {  get; set; }


        public int CreatedByUserID { get; set; }

        public int UpdatedByUserID { get; set; }

        public int Persmissions { get; set; }


        


    }
}
