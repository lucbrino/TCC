using BuffetRental.DTOs;

namespace BuffetRental.Services.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteResponseDto>> GetAllAsync(string? busca);
        Task<ClienteResponseDto> GetByIdAsync(long id);
        Task<ClienteResponseDto> CreateAsync(ClienteCreateDto dto);
        Task<ClienteResponseDto> UpdateAsync(long id, ClienteUpdateDto dto);
        Task DeleteAsync(long id);
    }
}
