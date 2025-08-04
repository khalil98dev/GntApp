using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s.User;

namespace BL_Core.Common.Authentification
{
    public interface IJwtTokenGenerator
    {
            string GenerateToken(clsUsers CurrentUser);
            string GenerateToken(UsersDTO CurrentUser);
    }
}
