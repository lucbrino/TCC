using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IQuoteRepository
    {
        Task<IEnumerable<Quote>> GetAllAsync(string? busca = null, QuoteStatus? status = null);
        Task<Quote?> GetByIdAsync(long id);
        Task<Quote?> GetByNumeroAsync(string numero);
        Task<string> GenerateNextNumeroAsync();
        Task<Quote> AddAsync(Quote quote);
        Task UpdateAsync(Quote quote);
        Task DeleteAsync(Quote quote);
    }
}
