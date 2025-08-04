namespace DTO_s.Auth
{
    public record AuthentificationResponse(
        int UserID, 
        int PersonID,
        string userName, 
        int DelegateID,
        string Token 
        );

}
