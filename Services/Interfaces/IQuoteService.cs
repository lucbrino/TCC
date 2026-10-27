using BuffetRental.DTOs;
using BuffetRental.Models.Enums;

namespace BuffetRental.Services.Interfaces
{
    public interface IQuoteService
    {
        Task<IEnumerable<QuoteResponseDto>> GetAllAsync(string? search = null, QuoteStatus? status = null);
        Task<QuoteResponseDto> GetByIdAsync(long id);
        Task<QuoteResponseDto> CreateAsync(QuoteCreateDto dto);
        Task<QuoteResponseDto> UpdateAsync(long id, QuoteUpdateDto dto);
        Task<QuoteResponseDto> ApproveAsync(long id);
        Task<QuoteResponseDto> RejectAsync(long id);
        Task DeleteAsync(long id);
    }
}
