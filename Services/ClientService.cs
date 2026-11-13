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
            var clients = await _repository.GetAllAsync(search);
            return clients.Select(ClientResponseDto.FromEntity);
        }

        public async Task<ClientResponseDto> GetByIdAsync(long id)
        {
            var client = await _repository.GetByIdAsync(id);
            if (client == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            return ClientResponseDto.FromEntity(client);
        }

        public async Task<ClientResponseDto> CreateAsync(ClientCreateDto dto)
        {
            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.BirthDate);
            await EnsureUniqueDocumentAsync(cleanCpf, cleanCnpj);

            var client = new Client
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

            var created = await _repository.AddAsync(client);
            return ClientResponseDto.FromEntity(created);
        }

        public async Task<ClientResponseDto> UpdateAsync(long id, ClientUpdateDto dto)
        {
            var client = await _repository.GetByIdAsync(id);
            if (client == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.BirthDate);
            await EnsureUniqueDocumentAsync(cleanCpf, cleanCnpj, id);

            client.Name = dto.Name.Trim();
            client.Email = dto.Email.Trim().ToLowerInvariant();
            client.Phone = dto.Phone.Trim();
            client.Cpf = cleanCpf;
            client.Cnpj = cleanCnpj;
            client.BirthDate = dto.BirthDate;
            client.Notes = CleanOptionalText(dto.Notes);
            client.Address = CleanOptionalText(dto.GetFormattedAddress());

            await _repository.UpdateAsync(client);
            return ClientResponseDto.FromEntity(client);
        }

        public async Task DeleteAsync(long id)
        {
            var client = await _repository.GetByIdAsync(id);
            if (client == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            await _repository.DeleteAsync(client);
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

        private async Task EnsureUniqueDocumentAsync(string? cpf, string? cnpj, long? excludeId = null)
        {
            var msg = excludeId.HasValue
                ? "Já existe outro cliente cadastrado com o {0} informado."
                : "Já existe um cliente cadastrado com o {0} informado.";

            if (!string.IsNullOrEmpty(cpf) && await _repository.ExistsCpfAsync(cpf, excludeId))
            {
                throw new ConflictException(string.Format(msg, "CPF"));
            }

            if (!string.IsNullOrEmpty(cnpj) && await _repository.ExistsCnpjAsync(cnpj, excludeId))
            {
                throw new ConflictException(string.Format(msg, "CNPJ"));
            }
        }
    }
}
