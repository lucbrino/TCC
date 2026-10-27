using BuffetRental.Models.Entities;

namespace BuffetRental.Repositories.Interfaces
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllAsync(string? search = null);
        Task<Client?> GetByIdAsync(long id);
        Task<bool> ExistsCpfAsync(string cpf, long? excludeId = null);
        Task<bool> ExistsCnpjAsync(string cnpj, long? excludeId = null);
        Task<Client> AddAsync(Client client);
        Task UpdateAsync(Client client);
        Task DeleteAsync(Client client);
    }
}
