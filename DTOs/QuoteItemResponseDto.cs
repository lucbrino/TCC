namespace BuffetRental.DTOs
{
    public class QuoteItemResponseDto
    {
        public long Id { get; set; }
        public long ItemId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal ValorDiaria { get; set; }
        public int Quantidade { get; set; }
        public decimal Subtotal { get; set; }
    }
}
