using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BuffetRental.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BuffetRental.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var adminEmail = _configuration["AdminCredentials:Email"] ?? "admin@buffet.com";
            var adminPassword = _configuration["AdminCredentials:Password"] ?? "admin123";

            if (request.Email != adminEmail || request.Password != adminPassword)
            {
                return Unauthorized(new { message = "E-mail ou senha inválidos." });
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"] ?? "DevelopmentSecretKey_Minimum32Characters!");
            var expiration = DateTime.UtcNow.AddHours(8);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, request.Email),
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

            return Ok(new LoginResponse
            {
                Token = tokenHandler.WriteToken(token),
                Expiration = expiration,
                Username = "Administrador"
            });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "admin@buffet.com";
            var name = User.FindFirstValue(ClaimTypes.Name) ?? "Administrador";
            var role = User.FindFirstValue(ClaimTypes.Role) ?? "Admin";

            return Ok(new
            {
                username = name,
                email = email,
                role = role,
                isAuthenticated = true
            });
        }
    }
}
