namespace DTO_s.Auth
{

    public class RegisterRequest
    {

        public enum eType { eDelegate = 1, eClient = 0 }

        public eType Type { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public int PersonID { get; set; }

        public RegisterRequest(int PersonID, string UserName, string Password, eType type)
        {
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            Type = type;
        }


    }

}
