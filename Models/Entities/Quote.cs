using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BuffetRental.Models.Enums;

namespace BuffetRental.Models.Entities
{
    [Table("orcamento")]
    public class Quote
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("numero")]
        [MaxLength(50)]
        public string Numero { get; set; } = string.Empty;

        [Required]
        [Column("cliente_id")]
        public long ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        [Column("evento")]
        [MaxLength(200)]
        public string? Evento { get; set; }

        [Required]
        [Column("data_inicio")]
        public DateOnly DataInicio { get; set; }

        [Required]
        [Column("data_fim")]
        public DateOnly DataFim { get; set; }

        [Column("dias")]
        public int Dias { get; set; }

        [Column("frete", TypeName = "decimal(18,2)")]
        public decimal Frete { get; set; }

        [Column("desconto", TypeName = "decimal(18,2)")]
        public decimal Desconto { get; set; }

        [Column("valor_total", TypeName = "decimal(18,2)")]
        public decimal ValorTotal { get; set; }

        [Required]
        [Column("status")]
        public QuoteStatus Status { get; set; } = QuoteStatus.Pending;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<QuoteItem> Itens { get; set; } = new();
    }
}
