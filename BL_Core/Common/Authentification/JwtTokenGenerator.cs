using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BL_Core.Common.Services;
using DTO_s.User;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BL_Core.Common.Authentification
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IDateTimeProvider _dateTimeProvider;

        public JwtTokenGenerator(IDateTimeProvider dateTimeProvider, IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
            _dateTimeProvider = dateTimeProvider;
        }

        public string GenerateToken(clsUsers user)
        {
            var siginingCerdentials = new SigningCredentials
                (
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                        SecurityAlgorithms.HmacSha256
                        );

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.NameId,user.PersonID.ToString()),
                new Claim(JwtRegisteredClaimNames.PreferredUsername,user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())

            };

            var securityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                expires: _dateTimeProvider.UtcNow.AddMinutes(1440),
                claims: claims,
                signingCredentials: siginingCerdentials
                    );


            return new JwtSecurityTokenHandler().WriteToken(securityToken);


        }

        public string GenerateToken(UsersDTO user)
        {
            var siginingCerdentials = new SigningCredentials
                (
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                        SecurityAlgorithms.HmacSha256
                        );

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.NameId,user.PersonID.ToString()),
                new Claim(JwtRegisteredClaimNames.PreferredUsername,user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())

            };

            var securityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                expires: _dateTimeProvider.UtcNow.AddMinutes(1440),
              //  audience: _jwtSettings.Issuer,
                claims: claims,
                signingCredentials: siginingCerdentials
                    );


            return new JwtSecurityTokenHandler().WriteToken(securityToken);


        }

    }
}
