using BuffetRental.Models.Entities;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IItemRepository
    {
        Task<IEnumerable<Item>> GetAllAsync(string? busca = null, string? categoria = null);
        Task<Item?> GetByIdAsync(long id);
        Task<Item?> GetByCodigoAsync(string codigo);
        Task<bool> ExistsCodigoAsync(string codigo, long? excludeId = null);
        Task<Item> AddAsync(Item item);
        Task UpdateAsync(Item item);
        Task DeleteAsync(Item item);
    }
}
