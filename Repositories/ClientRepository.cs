using System.Text.RegularExpressions;
using BuffetRental.Data;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Client>> GetAllAsync(string? search = null)
        {
            var query = _context.Clients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                var cleanDoc = Regex.Replace(search, @"\D", "");

                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.Email.ToLower().Contains(term) ||
                    (!string.IsNullOrEmpty(cleanDoc) &&
                        ((c.Cpf != null && c.Cpf.Contains(cleanDoc)) ||
                         (c.Cnpj != null && c.Cnpj.Contains(cleanDoc))))
                );
            }

            return await query.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Client?> GetByIdAsync(long id)
        {
            return await _context.Clients.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsCpfAsync(string cpf, long? excludeId = null)
        {
            return await _context.Clients.AnyAsync(c =>
                c.Cpf == cpf && (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<bool> ExistsCnpjAsync(string cnpj, long? excludeId = null)
        {
            return await _context.Clients.AnyAsync(c =>
                c.Cnpj == cnpj && (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<Client> AddAsync(Client client)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task UpdateAsync(Client client)
        {
            _context.Clients.Update(client);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Client client)
        {
            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
        }
    }
}
