using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BuffetRental.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public LoginResponse Authenticate(LoginRequest request)
        {
            ValidateCredentials(request);

            var expiration = DateTime.UtcNow.AddHours(8);
            var token = GenerateJwtToken(request.Email, expiration);

            return new LoginResponse
            {
                Token = token,
                Expiration = expiration,
                Username = "Administrador"
            };
        }

        private void ValidateCredentials(LoginRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new UnauthorizedException("E-mail e senha são obrigatórios.");
            }

            var adminEmail = _configuration["AdminCredentials:Email"] ?? "admin@buffet.com";
            var adminPassword = _configuration["AdminCredentials:Password"] ?? "admin123";

            if (!string.Equals(request.Email.Trim(), adminEmail, StringComparison.OrdinalIgnoreCase) ||
                request.Password != adminPassword)
            {
                throw new UnauthorizedException("E-mail ou senha inválidos.");
            }
        }

        private string GenerateJwtToken(string email, DateTime expiration)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var secretKey = _configuration["Jwt:Secret"] ?? "DevelopmentSecretKey_Minimum32Characters!";
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim(ClaimTypes.Name, "Administrador")
                }),
                Expires = expiration,
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
