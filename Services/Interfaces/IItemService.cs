using BuffetRental.DTOs;

namespace BuffetRental.Services.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemResponseDto>> GetAllAsync(string? busca = null, string? categoria = null);
        Task<ItemResponseDto> GetByIdAsync(long id);
        Task<ItemResponseDto> CreateAsync(ItemCreateDto dto);
        Task<ItemResponseDto> UpdateAsync(long id, ItemUpdateDto dto);
        Task DeleteAsync(long id);
    }
}
