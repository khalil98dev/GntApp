using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_s.Auth
{

    public record LoginRequest(
           string UserName,
           string Password
       ); 

}
