namespace BuffetRental.DTOs
{
    public class ItemResponseDto
    {
        public long Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int EstoqueTotal { get; set; }
        public int Alugado { get; set; }
        public int Disponivel => EstoqueTotal - Alugado;
        public decimal ValorDiaria { get; set; }
        public string? Descricao { get; set; }
    }
}
