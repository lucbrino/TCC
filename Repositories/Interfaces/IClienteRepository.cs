using BuffetRental.Models.Entities;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Cliente>> GetAllAsync(string? busca);
        Task<Cliente?> GetByIdAsync(long id);
        Task<bool> ExistsCpfAsync(string cpf, long? excludeId = null);
        Task<bool> ExistsCnpjAsync(string cnpj, long? excludeId = null);
        Task<Cliente> AddAsync(Cliente cliente);
        Task UpdateAsync(Cliente cliente);
        Task DeleteAsync(Cliente cliente);
    }
}
