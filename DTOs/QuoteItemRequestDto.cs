using System.ComponentModel.DataAnnotations;

namespace BuffetRental.DTOs
{
    public class QuoteItemRequestDto
    {
        [Required(ErrorMessage = "O ID do item é obrigatório.")]
        [Range(1, long.MaxValue, ErrorMessage = "O ID do item deve ser válido.")]
        public long ItemId { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 10000, ErrorMessage = "A quantidade deve ser de no mínimo 1 peça.")]
        public int Quantidade { get; set; }
    }
}
