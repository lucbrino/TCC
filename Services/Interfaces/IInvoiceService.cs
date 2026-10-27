using BuffetRental.DTOs;
using BuffetRental.Models.Enums;

namespace BuffetRental.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceResponseDto>> GetAllAsync(InvoiceStatus? status = null, string? search = null);
        Task<InvoiceResponseDto> GetByIdAsync(long id);
        Task<InvoiceResponseDto> GenerateFromQuoteAsync(long quoteId, InvoiceGenerateRequestDto? request = null);
        Task<InvoiceResponseDto> MarkAsPaidAsync(long id);
        Task<InvoiceResponseDto> CancelAsync(long id);
    }
}
