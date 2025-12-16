using ECommerce_MyApp.Application.Interfaces;
using ECommerce_MyApp.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce_MyApp.Application.Services
{
    public class TokenService : IToken
    {
        private readonly IConfiguration _config;
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expiresInMinutes;

        public TokenService(IConfiguration config)
        {
            _config = config;
            _key = _config["Jwt:Key"];
            _issuer = _config["Jwt:Issuer"];
            _audience = _config["Jwt:Audience"];
            _expiresInMinutes = int.Parse(_config["Jwt:ExpiresInMinutes"] ?? "60");
        }

        public int GetExpiryInMinutes() => _expiresInMinutes;

        public string CreateToken(Users user)
        {
            var claims = new List<Claim>
                                    {
                                    new Claim(JwtRegisteredClaimNames.UniqueName, user.USERNAME),
                                    new Claim(JwtRegisteredClaimNames.Email, user.EMAIL),
                                    new Claim(ClaimTypes.Role, user.ROLE),
                                    new Claim(ClaimTypes.Gender, user.GENDER)
                                    };


            var keyBytes = Convert.FromHexString(_key);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expiresInMinutes),
            signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
