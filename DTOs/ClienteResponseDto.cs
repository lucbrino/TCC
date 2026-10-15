using BuffetRental.Models.Entities;

namespace BuffetRental.DTOs
{
    public class ClienteResponseDto
    {
        public long Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string? Cpf { get; set; }
        public string? Cnpj { get; set; }
        public DateOnly? DataNascimento { get; set; }
        public string? Observacao { get; set; }
        public string? EnderecoCliente { get; set; }

        public static ClienteResponseDto FromEntity(Cliente cliente)
        {
            return new ClienteResponseDto
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Celular = cliente.Celular,
                Cpf = cliente.Cpf,
                Cnpj = cliente.Cnpj,
                DataNascimento = cliente.DataNascimento,
                Observacao = cliente.Observacao,
                EnderecoCliente = cliente.EnderecoCliente
            };
        }
    }
}
