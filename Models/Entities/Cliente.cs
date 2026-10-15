using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuffetRental.Models.Entities
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column("celular")]
        public string Celular { get; set; } = string.Empty;

        [Required]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("cpf")]
        public string? Cpf { get; set; }

        [Column("data_nascimento")]
        public DateOnly? DataNascimento { get; set; }

        [Column("observacao")]
        public string? Observacao { get; set; }

        [Column("cnpj")]
        public string? Cnpj { get; set; }

        [Column("endereco_cliente")]
        public string? EnderecoCliente { get; set; }
    }
}
