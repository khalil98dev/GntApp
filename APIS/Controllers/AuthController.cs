using BL_Core.Services.Authentification;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTO_s.Auth;
using BL_Core;
using Microsoft.AspNetCore.Authorization;

namespace APIS.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthentificationService _authentificationService;

        protected int DelegateID { get; set; }

        public AuthController(IAuthentificationService authentificationService)
        {
            _authentificationService = authentificationService;
        }

        [HttpPost("register")]
        
        public IActionResult Register(RegisterRequest register)
        {

            var newReg = new clsUsers
            {
                PersonID = register.PersonID,
                UserName = register.UserName,
                Password = register.Password
            };


            if(register.Type == RegisterRequest.eType.eDelegate) // Delegate 
            {
                newReg.Persmissions = 2500; // 
            }

            if(register.Type == RegisterRequest.eType.eClient) // Clients 
            {
                newReg.Persmissions = 3500; 
            }


            var authResult = _authentificationService.Register(newReg);

            var response = new AuthentificationResponse(authResult.user.UserID,
                                                        authResult.user.PersonID,
                                                        authResult.user.UserName,
                                                        authResult.DelegateID,
                                                        authResult.Token)
                                                      ;
            DelegateID = authResult.DelegateID;
            return Ok(response);

        }
        [HttpPost("Login")]

        public IActionResult Login(LoginRequest login)
        {
            var authResult = _authentificationService.Login(login.UserName,
                                                            login.Password);




            var response = new AuthentificationResponse(authResult.user.UserID,
                                                        authResult.user.PersonID,
                                                        authResult.user.UserName,
                                                        authResult.DelegateID,
                                                        authResult.Token);
            DelegateID = authResult.DelegateID;
            return Ok(response);
        }

    }
}
