using BuffetRental.DTOs;

namespace BuffetRental.Services.Interfaces
{
    public interface IAuthService
    {
        LoginResponse Authenticate(LoginRequest request);
    }
}
