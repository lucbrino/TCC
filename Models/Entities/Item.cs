using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuffetRental.Models.Entities
{
    [Table("item")]
    public class Item
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("codigo")]
        [MaxLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [Column("nome")]
        [MaxLength(200)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column("categoria")]
        [MaxLength(100)]
        public string Categoria { get; set; } = string.Empty;

        [Required]
        [Column("estoque_total")]
        public int EstoqueTotal { get; set; }

        [Column("alugado")]
        public int Alugado { get; set; } = 0;

        [Required]
        [Column("valor_diaria", TypeName = "decimal(18,2)")]
        public decimal ValorDiaria { get; set; }

        [Column("descricao")]
        [MaxLength(1000)]
        public string? Descricao { get; set; }
    }
}
