
namespace BL_Core.Services.Authentification
{
    public interface IAuthentificationService
    {
        public AuthentificationResultDTO Login(string userName,string Password);
        public AuthentificationResult Register(clsUsers user);

    }
}
