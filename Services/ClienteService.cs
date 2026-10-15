using System.Text.RegularExpressions;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ClienteResponseDto>> GetAllAsync(string? busca)
        {
            var customers = await _repository.GetAllAsync(busca);
            return customers.Select(ClienteResponseDto.FromEntity);
        }

        public async Task<ClienteResponseDto> GetByIdAsync(long id)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            return ClienteResponseDto.FromEntity(customer);
        }

        public async Task<ClienteResponseDto> CreateAsync(ClienteCreateDto dto)
        {
            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.DataNascimento);
            await EnsureUniqueDocumentOnCreateAsync(cleanCpf, cleanCnpj);

            var customer = new Cliente
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                Celular = dto.Celular.Trim(),
                Cpf = cleanCpf,
                Cnpj = cleanCnpj,
                DataNascimento = dto.DataNascimento,
                Observacao = CleanOptionalText(dto.Observacao),
                EnderecoCliente = CleanOptionalText(dto.ObterEnderecoFormatado())
            };

            var created = await _repository.AddAsync(customer);
            return ClienteResponseDto.FromEntity(created);
        }

        public async Task<ClienteResponseDto> UpdateAsync(long id, ClienteUpdateDto dto)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
            {
                throw new NotFoundException($"Cliente com ID {id} não foi encontrado.");
            }

            var cleanCpf = CleanDocument(dto.Cpf);
            var cleanCnpj = CleanDocument(dto.Cnpj);

            ValidateDocuments(cleanCpf, cleanCnpj);
            ValidateBirthDate(dto.DataNascimento);
            await EnsureUniqueDocumentOnUpdateAsync(id, cleanCpf, cleanCnpj);

            ApplyCustomerUpdates(customer, dto, cleanCpf, cleanCnpj);
            await _repository.UpdateAsync(customer);

            return ClienteResponseDto.FromEntity(customer);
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

        private static string? CleanDocument(string? document)
        {
            return string.IsNullOrWhiteSpace(document) ? null : Regex.Replace(document, @"\D", "");
        }

        private static string? CleanOptionalText(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private static void ValidateDocuments(string? cpf, string? cnpj)
        {
            if (string.IsNullOrEmpty(cpf) && string.IsNullOrEmpty(cnpj))
            {
                throw new ValidationException("É obrigatório informar o CPF ou o CNPJ do cliente.");
            }

            if (!string.IsNullOrEmpty(cpf) && !string.IsNullOrEmpty(cnpj))
            {
                throw new ValidationException("Não é permitido cadastrar CPF e CNPJ simultaneamente. Informe apenas um documento.");
            }
        }

        private static void ValidateBirthDate(DateOnly? birthDate)
        {
            if (birthDate.HasValue && birthDate.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ValidationException("A data de nascimento não pode ser uma data futura.");
            }
        }

        private async Task EnsureUniqueDocumentOnCreateAsync(string? cpf, string? cnpj)
        {
            if (!string.IsNullOrEmpty(cpf) && await _repository.ExistsCpfAsync(cpf))
            {
                throw new ConflictException("Já existe um cliente cadastrado com este CPF.");
            }

            if (!string.IsNullOrEmpty(cnpj) && await _repository.ExistsCnpjAsync(cnpj))
            {
                throw new ConflictException("Já existe um cliente cadastrado com este CNPJ.");
            }
        }

        private async Task EnsureUniqueDocumentOnUpdateAsync(long id, string? cpf, string? cnpj)
        {
            if (!string.IsNullOrEmpty(cpf) && await _repository.ExistsCpfAsync(cpf, id))
            {
                throw new ConflictException("Este CPF já está cadastrado para outro cliente.");
            }

            if (!string.IsNullOrEmpty(cnpj) && await _repository.ExistsCnpjAsync(cnpj, id))
            {
                throw new ConflictException("Este CNPJ já está cadastrado para outro cliente.");
            }
        }

        private static void ApplyCustomerUpdates(Cliente customer, ClienteUpdateDto dto, string? cleanCpf, string? cleanCnpj)
        {
            customer.Nome = dto.Nome.Trim();
            customer.Email = dto.Email.Trim().ToLowerInvariant();
            customer.Celular = dto.Celular.Trim();
            customer.Cpf = cleanCpf;
            customer.Cnpj = cleanCnpj;
            customer.DataNascimento = dto.DataNascimento;
            customer.Observacao = CleanOptionalText(dto.Observacao);
            customer.EnderecoCliente = CleanOptionalText(dto.ObterEnderecoFormatado());
        }
    }
}
