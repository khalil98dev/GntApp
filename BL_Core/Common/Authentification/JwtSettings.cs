using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_Core.Common.Authentification
{
    public class JwtSettings
    {
            public const string SectionName = "JwtSettings";
            public string Secret { get; init; }
            public string Issuer { get; init; }
            public int ExpirationMinutes { get; init; }
    }
}
