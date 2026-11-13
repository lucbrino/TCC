using BuffetRental.Data;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _context;

        public ItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Item>> GetAllAsync(string? search = null, string? category = null)
        {
            var query = _context.Items.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                var normalizedCategory = category.Trim().ToLower();
                query = query.Where(i => i.Category.ToLower() == normalizedCategory);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim().ToLower();
                query = query.Where(i =>
                    i.Name.ToLower().Contains(searchTerm) ||
                    i.Code.ToLower().Contains(searchTerm) ||
                    (i.Description != null && i.Description.ToLower().Contains(searchTerm))
                );
            }

            return await query.OrderBy(i => i.Name).ToListAsync();
        }

        public async Task<Item?> GetByIdAsync(long id)
        {
            return await _context.Items.FirstOrDefaultAsync(i => i.Id == id);
        }


        public async Task<IEnumerable<string>> GetCodesByPrefixAsync(string prefix)
        {
            var prefixUpper = prefix.Trim().ToUpper() + "-";
            return await _context.Items
                .AsNoTracking()
                .Where(i => i.Code.ToUpper().StartsWith(prefixUpper))
                .Select(i => i.Code)
                .ToListAsync();
        }

        public async Task<bool> ExistsCodeAsync(string code, long? excludeId = null)
        {
            var codeTrim = code.Trim().ToUpper();
            return await _context.Items.AnyAsync(i =>
                i.Code.ToUpper() == codeTrim && (!excludeId.HasValue || i.Id != excludeId.Value));
        }

        public async Task<Item> AddAsync(Item item)
        {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(Item item)
        {
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Item item)
        {
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
