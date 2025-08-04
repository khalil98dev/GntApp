
namespace DTO_s.User
{
    public class UsersDTO
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? UpdatedByUserID { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public bool Permissions { get; set; }

        public UsersDTO() { }

        public UsersDTO(int userID, int personID, string userName, string password, int? createdByUserID, int? updatedByUserID, bool? isActive, bool? isDeleted, bool permissions)
        {
            this.UserID = userID;
            this.PersonID = personID;
            this.UserName = userName;
            this.Password = password;
            this.CreatedByUserID = createdByUserID;
            this.UpdatedByUserID = updatedByUserID;
            this.IsActive = isActive;
            this.IsDeleted = isDeleted;
            this.Permissions = permissions;
        }


        public record CreateDTO(int PersonID, string UserName, string Password,
               int CreatedByUserID, int Persmissions);

        public record UpdateDTO(string UserName, string Password,
            int UpdatedByUserID, int Persmissions);
    }

}
