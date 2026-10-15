using System.Security.Claims;
using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Fact]
        public void Login_WithValidCredentials_ReturnsOkWithLoginResponse()
        {
            // Arrange
            var request = new LoginRequest { Email = "admin@buffet.com", Password = "admin123" };
            var expectedResponse = new LoginResponse
            {
                Token = "fake-jwt-token",
                Expiration = DateTime.UtcNow.AddHours(8),
                Username = "Administrador"
            };

            _authServiceMock.Setup(s => s.Authenticate(request))
                .Returns(expectedResponse);

            // Act
            var result = _controller.Login(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.Equal("fake-jwt-token", response.Token);
            Assert.Equal("Administrador", response.Username);
        }

        [Fact]
        public void Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var request = new LoginRequest { Email = "admin@buffet.com", Password = "wrong" };
            _authServiceMock.Setup(s => s.Authenticate(request))
                .Throws(new UnauthorizedException("E-mail ou senha inválidos."));

            // Act
            var result = _controller.Login(request);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.NotNull(unauthorizedResult.Value);
        }

        [Fact]
        public void GetCurrentUser_ReturnsAuthenticatedAdminClaims()
        {
            // Arrange
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Email, "admin@buffet.com"),
                new Claim(ClaimTypes.Name, "Administrador"),
                new Claim(ClaimTypes.Role, "Admin")
            }, "TestAuth"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            // Act
            var result = _controller.GetCurrentUser();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
