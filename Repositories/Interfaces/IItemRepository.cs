using BuffetRental.Models.Entities;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IItemRepository
    {
        Task<IEnumerable<Item>> GetAllAsync(string? search = null, string? category = null);
        Task<Item?> GetByIdAsync(long id);
        Task<IEnumerable<string>> GetCodesByPrefixAsync(string prefix);
        Task<bool> ExistsCodeAsync(string code, long? excludeId = null);
        Task<Item> AddAsync(Item item);
        Task UpdateAsync(Item item);
        Task DeleteAsync(Item item);
    }
}
