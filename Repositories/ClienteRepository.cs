using System.Text.RegularExpressions;
using BuffetRental.Data;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync(string? busca)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var term = busca.Trim().ToLower();
                var cleanDoc = Regex.Replace(busca, @"\D", "");

                query = query.Where(c =>
                    c.Nome.ToLower().Contains(term) ||
                    c.Email.ToLower().Contains(term) ||
                    (!string.IsNullOrEmpty(cleanDoc) &&
                        ((c.Cpf != null && c.Cpf.Contains(cleanDoc)) ||
                         (c.Cnpj != null && c.Cnpj.Contains(cleanDoc))))
                );
            }

            return await query.OrderBy(c => c.Nome).ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(long id)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsCpfAsync(string cpf, long? excludeId = null)
        {
            return await _context.Clientes.AnyAsync(c =>
                c.Cpf == cpf && (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<bool> ExistsCnpjAsync(string cnpj, long? excludeId = null)
        {
            return await _context.Clientes.AnyAsync(c =>
                c.Cnpj == cnpj && (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<Cliente> AddAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }
}
