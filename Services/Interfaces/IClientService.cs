using BuffetRental.DTOs;

namespace BuffetRental.Services.Interfaces
{
    public interface IClientService
    {
        Task<IEnumerable<ClientResponseDto>> GetAllAsync(string? search = null);
        Task<ClientResponseDto> GetByIdAsync(long id);
        Task<ClientResponseDto> CreateAsync(ClientCreateDto dto);
        Task<ClientResponseDto> UpdateAsync(long id, ClientUpdateDto dto);
        Task DeleteAsync(long id);
    }
}
