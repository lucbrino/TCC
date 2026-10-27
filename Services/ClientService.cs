using System.Text.RegularExpressions;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ClientResponseDto>> GetAllAsync(string? search = null)
        {
            var customers = await _repository.GetAllAsync(search);
            return customers.Select(ClientResponseDto.FromEntity);
        }

        public async Task<ClientResponseDto> GetByIdAsync(long id)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            return ClientResponseDto.FromEntity(customer);
        }

        public async Task<ClientResponseDto> CreateAsync(ClientCreateDto dto)
        {
            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.BirthDate);
            await EnsureUniqueDocumentOnCreateAsync(cleanCpf, cleanCnpj);

            var customer = new Client
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                Phone = dto.Phone.Trim(),
                Cpf = cleanCpf,
                Cnpj = cleanCnpj,
                BirthDate = dto.BirthDate,
                Notes = CleanOptionalText(dto.Notes),
                Address = CleanOptionalText(dto.GetFormattedAddress())
            };

            var created = await _repository.AddAsync(customer);
            return ClientResponseDto.FromEntity(created);
        }

        public async Task<ClientResponseDto> UpdateAsync(long id, ClientUpdateDto dto)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.BirthDate);
            await EnsureUniqueDocumentOnUpdateAsync(cleanCpf, cleanCnpj, id);

            customer.Name = dto.Name.Trim();
            customer.Email = dto.Email.Trim().ToLowerInvariant();
            customer.Phone = dto.Phone.Trim();
            customer.Cpf = cleanCpf;
            customer.Cnpj = cleanCnpj;
            customer.BirthDate = dto.BirthDate;
            customer.Notes = CleanOptionalText(dto.Notes);
            customer.Address = CleanOptionalText(dto.GetFormattedAddress());

            await _repository.UpdateAsync(customer);
            return ClientResponseDto.FromEntity(customer);
        }

        public async Task DeleteAsync(long id)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            await _repository.DeleteAsync(customer);
        }

        private static string? CleanDocument(string? doc)
        {
            if (string.IsNullOrWhiteSpace(doc))
            {
                return null;
            }

            var clean = Regex.Replace(doc, @"\D", "");
            return string.IsNullOrEmpty(clean) ? null : clean;
        }

        private static string? CleanOptionalText(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private static void ValidateDocuments(string? cpf, string? cnpj)
        {
            var hasCpf = !string.IsNullOrEmpty(cpf);
            var hasCnpj = !string.IsNullOrEmpty(cnpj);

            if (!hasCpf && !hasCnpj)
            {
                throw new ValidationException("É obrigatório informar ao menos um documento de identificação (CPF ou CNPJ).");
            }

            if (hasCpf && hasCnpj)
            {
                throw new ValidationException("Informe apenas um documento: CPF (Pessoa Física) ou CNPJ (Pessoa Jurídica), não ambos.");
            }
        }

        private static void ValidateBirthDate(DateOnly? birthDate)
        {
            if (!birthDate.HasValue)
            {
                return;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (birthDate.Value > today)
            {
                throw new ValidationException("A data de nascimento/fundação não pode ser uma data futura.");
            }
        }

        private async Task EnsureUniqueDocumentOnCreateAsync(string? cpf, string? cnpj)
        {
            if (!string.IsNullOrEmpty(cpf) && await _repository.ExistsCpfAsync(cpf))
            {
                throw new ConflictException("Já existe um cliente cadastrado com o CPF informado.");
            }

            if (!string.IsNullOrEmpty(cnpj) && await _repository.ExistsCnpjAsync(cnpj))
            {
                throw new ConflictException("Já existe um cliente cadastrado com o CNPJ informado.");
            }
        }

        private async Task EnsureUniqueDocumentOnUpdateAsync(string? cpf, string? cnpj, long currentId)
        {
            if (!string.IsNullOrEmpty(cpf) && await _repository.ExistsCpfAsync(cpf, currentId))
            {
                throw new ConflictException("Já existe outro cliente cadastrado com o CPF informado.");
            }

            if (!string.IsNullOrEmpty(cnpj) && await _repository.ExistsCnpjAsync(cnpj, currentId))
            {
                throw new ConflictException("Já existe outro cliente cadastrado com o CNPJ informado.");
            }
        }
    }
}
