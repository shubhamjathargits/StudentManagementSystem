using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentManagementAPI.Models.DTOs;

namespace StudentManagementAPI.Services
{
    /// <summary>
    /// Handles credential validation and JWT token generation.
    /// For this assignment a single admin account (from configuration) is used
    /// instead of a full user table, keeping the scope focused on the Student CRUD API.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public AuthService(IConfiguration config)
        {
            _config = config;
        }

        public string? Authenticate(LoginDto login)
        {
            var adminUsername = _config["AdminUser:Username"];
            var adminPassword = _config["AdminUser:Password"];

            if (login.Username != adminUsername || login.Password != adminPassword)
            {
                return null;
            }

            return GenerateJwtToken(login.Username);
        }

        private string GenerateJwtToken(string username)
        {
            var jwtKey = _config["Jwt:Key"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, username)
            };

            var expiryMinutes = double.Parse(_config["Jwt:ExpiryInMinutes"] ?? "60");

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
