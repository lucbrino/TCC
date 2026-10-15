using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BuffetRental.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly IConfiguration _configuration;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            var inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Secret", "UnitTestingSecretKeyWithAtLeast32CharactersLong!" },
                { "Jwt:Issuer", "BuffetRentalTestIssuer" },
                { "Jwt:Audience", "BuffetRentalTestAudience" },
                { "AdminCredentials:Email", "admin@buffet.com" },
                { "AdminCredentials:Password", "admin123" }
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _authService = new AuthService(_configuration);
        }

        [Fact]
        public void Authenticate_WithValidCredentials_ReturnsLoginResponseWithJwtToken()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "admin@buffet.com",
                Password = "admin123"
            };

            // Act
            var response = _authService.Authenticate(request);

            // Assert
            Assert.NotNull(response);
            Assert.False(string.IsNullOrWhiteSpace(response.Token));
            Assert.Equal("Administrador", response.Username);
            Assert.True(response.Expiration > DateTime.UtcNow);
        }

        [Fact]
        public void Authenticate_WithInvalidPassword_ThrowsUnauthorizedException()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "admin@buffet.com",
                Password = "wrongpassword"
            };

            // Act & Assert
            var ex = Assert.Throws<UnauthorizedException>(() => _authService.Authenticate(request));
            Assert.Equal("E-mail ou senha inválidos.", ex.Message);
        }

        [Fact]
        public void Authenticate_WithInvalidEmail_ThrowsUnauthorizedException()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "other@buffet.com",
                Password = "admin123"
            };

            // Act & Assert
            var ex = Assert.Throws<UnauthorizedException>(() => _authService.Authenticate(request));
            Assert.Equal("E-mail ou senha inválidos.", ex.Message);
        }

        [Theory]
        [InlineData("", "admin123")]
        [InlineData("admin@buffet.com", "")]
        [InlineData(null, "admin123")]
        [InlineData("admin@buffet.com", null)]
        public void Authenticate_WithEmptyCredentials_ThrowsUnauthorizedException(string? email, string? password)
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = email!,
                Password = password!
            };

            // Act & Assert
            Assert.Throws<UnauthorizedException>(() => _authService.Authenticate(request));
        }
    }
}
