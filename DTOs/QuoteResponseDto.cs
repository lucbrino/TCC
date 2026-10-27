using BuffetRental.Models.Enums;

namespace BuffetRental.DTOs
{
    public class QuoteResponseDto
    {
        public long Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public long ClienteId { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public string? Evento { get; set; }
        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }
        public int Dias { get; set; }
        public decimal SubtotalLocacao { get; set; }
        public decimal Frete { get; set; }
        public decimal Desconto { get; set; }
        public decimal ValorTotal { get; set; }
        public QuoteStatus Status { get; set; }
        public string StatusDescricao { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<QuoteItemResponseDto> Itens { get; set; } = new();
    }
}
