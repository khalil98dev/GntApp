
using DTO_s.User;

namespace BL_Core.Services.Authentification
{
    public record AuthentificationResultDTO(
        UsersDTO user,
        int DelegateID,
        string Token 
        );

    public record AuthentificationResult(
       clsUsers user,
       int DelegateID,
       string Token
       );



}
