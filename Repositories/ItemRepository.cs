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

        public async Task<IEnumerable<Item>> GetAllAsync(string? busca = null, string? categoria = null)
        {
            var query = _context.Itens.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                var catTrim = categoria.Trim().ToLower();
                query = query.Where(i => i.Categoria.ToLower() == catTrim);
            }

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var term = busca.Trim().ToLower();
                query = query.Where(i =>
                    i.Nome.ToLower().Contains(term) ||
                    i.Codigo.ToLower().Contains(term) ||
                    (i.Descricao != null && i.Descricao.ToLower().Contains(term))
                );
            }

            return await query.OrderBy(i => i.Nome).ToListAsync();
        }

        public async Task<Item?> GetByIdAsync(long id)
        {
            return await _context.Itens.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Item?> GetByCodigoAsync(string codigo)
        {
            var cod = codigo.Trim().ToUpper();
            return await _context.Itens.FirstOrDefaultAsync(i => i.Codigo == cod);
        }

        public async Task<bool> ExistsCodigoAsync(string codigo, long? excludeId = null)
        {
            var cod = codigo.Trim().ToUpper();
            return await _context.Itens.AnyAsync(i =>
                i.Codigo == cod && (!excludeId.HasValue || i.Id != excludeId.Value));
        }

        public async Task<Item> AddAsync(Item item)
        {
            _context.Itens.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(Item item)
        {
            _context.Itens.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Item item)
        {
            _context.Itens.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
