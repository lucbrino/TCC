using System.ComponentModel.DataAnnotations;

namespace BuffetRental.DTOs
{
    public class QuoteUpdateDto
    {
        [Required(ErrorMessage = "O cliente contratante é obrigatório.")]
        [Range(1, long.MaxValue, ErrorMessage = "O ID do cliente deve ser válido.")]
        public long ClientId { get; set; }

        [MaxLength(200, ErrorMessage = "O nome/tipo do evento deve ter no máximo 200 caracteres.")]
        public string? EventName { get; set; }

        [Required(ErrorMessage = "A data de início / entrega é obrigatória.")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "A data de devolução prevista é obrigatória.")]
        public DateOnly EndDate { get; set; }

        [Range(0, 1000000, ErrorMessage = "O frete deve ser um valor positivo.")]
        public decimal Freight { get; set; } = 0;

        [Range(0, 1000000, ErrorMessage = "O desconto deve ser um valor positivo.")]
        public decimal Discount { get; set; } = 0;

        [Required(ErrorMessage = "A lista de itens do orçamento é obrigatória.")]
        [MinLength(1, ErrorMessage = "O orçamento deve conter pelo menos um item.")]
        public List<QuoteItemRequestDto> Items { get; set; } = new();
    }
}
