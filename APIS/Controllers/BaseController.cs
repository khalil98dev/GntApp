using System.Security.Claims;
using BL_Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIS.Controllers
{
  public class BaseController : ControllerBase
{
        protected int PersonID => int.Parse(User.Claims.ToList()[1].Value.ToString());
                                   

        protected int DelegateID =>
                                    clsDelegate.GetDelegateByPersonID(PersonID).DelegateID;
    }
}
