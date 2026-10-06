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
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Column("celular")]
        public string Celular { get; set; } = string.Empty;

        [Column("cpf")]
        public string? Cpf { get; set; }

        [Column("cnpj")]
        public string? Cnpj { get; set; }

        [Required]
        [Column("data_nascimento")]
        public DateOnly DataNascimento { get; set; }

        [Column("observacao")]
        public string? Observacao { get; set; }

        // Campos de Endereço (obrigatórios)
        [Required]
        [Column("cep")]
        public string Cep { get; set; } = string.Empty;

        [Required]
        [Column("logradouro")]
        public string Logradouro { get; set; } = string.Empty;

        [Required]
        [Column("numero")]
        public string Numero { get; set; } = string.Empty;

        [Column("complemento")]
        public string? Complemento { get; set; }

        [Required]
        [Column("cidade")]
        public string Cidade { get; set; } = string.Empty;

        [Required]
        [Column("estado")]
        public string Estado { get; set; } = string.Empty;
    }
}
