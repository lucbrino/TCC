using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync(InvoiceStatus? status = null, string? search = null);
        Task<Invoice?> GetByIdAsync(long id);
        Task<Invoice?> GetByQuoteIdAsync(long quoteId);
        Task<string> GenerateNextNumberAsync();
        Task<Invoice> AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
    }
}
