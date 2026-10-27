namespace BuffetRental.DTOs
{
    public class QuoteItemResponseDto
    {
        public long Id { get; set; }
        public long ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal DailyRate { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}
