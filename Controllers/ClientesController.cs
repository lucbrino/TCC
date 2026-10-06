using System.Text.RegularExpressions;
using BuffetRental.Data;
using BuffetRental.DTOs;
using BuffetRental.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Route("api/customers")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(AppDbContext context, ILogger<ClientesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Lista todos os clientes cadastrados com suporte a busca opcional por termo.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClienteResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string? busca)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var searchTerm = busca.Trim().ToLower();
                var cleanDocument = Regex.Replace(busca, @"\D", "");

                query = query.Where(customer =>
                    customer.Nome.ToLower().Contains(searchTerm) ||
                    customer.Email.ToLower().Contains(searchTerm) ||
                    (cleanDocument != "" && ((customer.Cpf != null && customer.Cpf.Contains(cleanDocument)) || (customer.Cnpj != null && customer.Cnpj.Contains(cleanDocument))))
                );
            }

            var customerList = await query
                .OrderBy(customer => customer.Nome)
                .Select(customer => ClienteResponseDto.FromEntity(customer))
                .ToListAsync();

            return Ok(customerList);
        }

        /// <summary>
        /// Busca um cliente pelo ID.
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id)
        {
            var customer = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(existingCustomer => existingCustomer.Id == id);

            if (customer == null)
            {
                return NotFound(new { message = $"Cliente com ID {id} não foi encontrado." });
            }

            return Ok(ClienteResponseDto.FromEntity(customer));
        }

        /// <summary>
        /// Cadastra um novo cliente com validação de documentos (CPF ou CNPJ exclusivo), dados de contato e endereço.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] ClienteCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cleanCpf = string.IsNullOrWhiteSpace(dto.Cpf) ? null : Regex.Replace(dto.Cpf, @"\D", "");
            var cleanCnpj = string.IsNullOrWhiteSpace(dto.Cnpj) ? null : Regex.Replace(dto.Cnpj, @"\D", "");

            // Verificar duplicidade de CPF / CNPJ se cadastrado
            if (!string.IsNullOrEmpty(cleanCpf))
            {
                var cpfAlreadyExists = await _context.Clientes.AnyAsync(existingCustomer => existingCustomer.Cpf == cleanCpf);
                if (cpfAlreadyExists)
                {
                    return Conflict(new { message = "Já existe um cliente cadastrado com este CPF." });
                }
            }

            if (!string.IsNullOrEmpty(cleanCnpj))
            {
                var cnpjAlreadyExists = await _context.Clientes.AnyAsync(existingCustomer => existingCustomer.Cnpj == cleanCnpj);
                if (cnpjAlreadyExists)
                {
                    return Conflict(new { message = "Já existe um cliente cadastrado com este CNPJ." });
                }
            }

            var cleanZipCode = Regex.Replace(dto.Cep, @"\D", "");

            var newCustomer = new Cliente
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                Celular = dto.Celular.Trim(),
                Cpf = cleanCpf,
                Cnpj = cleanCnpj,
                DataNascimento = dto.DataNascimento!.Value,
                Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim(),
                Cep = cleanZipCode,
                Logradouro = dto.Logradouro.Trim(),
                Numero = dto.Numero.Trim(),
                Complemento = string.IsNullOrWhiteSpace(dto.Complemento) ? null : dto.Complemento.Trim(),
                Cidade = dto.Cidade.Trim(),
                Estado = dto.Estado.Trim().ToUpperInvariant()
            };

            _context.Clientes.Add(newCustomer);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cliente {Id} ({Nome}) cadastrado com sucesso.", newCustomer.Id, newCustomer.Nome);

            var responseDto = ClienteResponseDto.FromEntity(newCustomer);
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.Id }, responseDto);
        }

        /// <summary>
        /// Atualiza os dados de um cliente existente.
        /// </summary>
        [HttpPut("{id:long}")]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(long id, [FromBody] ClienteUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _context.Clientes.FirstOrDefaultAsync(existingCustomer => existingCustomer.Id == id);
            if (customer == null)
            {
                return NotFound(new { message = $"Cliente com ID {id} não foi encontrado." });
            }

            var cleanCpf = string.IsNullOrWhiteSpace(dto.Cpf) ? null : Regex.Replace(dto.Cpf, @"\D", "");
            var cleanCnpj = string.IsNullOrWhiteSpace(dto.Cnpj) ? null : Regex.Replace(dto.Cnpj, @"\D", "");

            // Verificar se o documento já está em uso por outro cliente
            if (!string.IsNullOrEmpty(cleanCpf))
            {
                var isDuplicateCpf = await _context.Clientes.AnyAsync(existingCustomer => existingCustomer.Cpf == cleanCpf && existingCustomer.Id != id);
                if (isDuplicateCpf)
                {
                    return Conflict(new { message = "Este CPF já está cadastrado para outro cliente." });
                }
            }

            if (!string.IsNullOrEmpty(cleanCnpj))
            {
                var isDuplicateCnpj = await _context.Clientes.AnyAsync(existingCustomer => existingCustomer.Cnpj == cleanCnpj && existingCustomer.Id != id);
                if (isDuplicateCnpj)
                {
                    return Conflict(new { message = "Este CNPJ já está cadastrado para outro cliente." });
                }
            }

            var cleanZipCode = Regex.Replace(dto.Cep, @"\D", "");

            customer.Nome = dto.Nome.Trim();
            customer.Email = dto.Email.Trim().ToLowerInvariant();
            customer.Celular = dto.Celular.Trim();
            customer.Cpf = cleanCpf;
            customer.Cnpj = cleanCnpj;
            customer.DataNascimento = dto.DataNascimento!.Value;
            customer.Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim();
            customer.Cep = cleanZipCode;
            customer.Logradouro = dto.Logradouro.Trim();
            customer.Numero = dto.Numero.Trim();
            customer.Complemento = string.IsNullOrWhiteSpace(dto.Complemento) ? null : dto.Complemento.Trim();
            customer.Cidade = dto.Cidade.Trim();
            customer.Estado = dto.Estado.Trim().ToUpperInvariant();

            await _context.SaveChangesAsync();

            _logger.LogInformation("Cliente {Id} ({Nome}) atualizado com sucesso.", customer.Id, customer.Nome);

            return Ok(ClienteResponseDto.FromEntity(customer));
        }

        /// <summary>
        /// Remove um cliente pelo ID.
        /// </summary>
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var customer = await _context.Clientes.FirstOrDefaultAsync(existingCustomer => existingCustomer.Id == id);
            if (customer == null)
            {
                return NotFound(new { message = $"Cliente com ID {id} não foi encontrado." });
            }

            _context.Clientes.Remove(customer);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cliente {Id} removido com sucesso.", id);

            return NoContent();
        }
    }
}
