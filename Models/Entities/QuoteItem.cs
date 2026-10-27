using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuffetRental.Models.Entities
{
    [Table("item_orcamento")]
    public class QuoteItem
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("quote_id")]
        public long QuoteId { get; set; }

        public Quote? Quote { get; set; }

        [Required]
        [Column("item_id")]
        public long ItemId { get; set; }

        public Item? Item { get; set; }

        [Required]
        [Column("quantidade")]
        public int Quantidade { get; set; }

        [Required]
        [Column("valor_diaria", TypeName = "decimal(18,2)")]
        public decimal ValorDiaria { get; set; }

        [Column("subtotal", TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }
}
