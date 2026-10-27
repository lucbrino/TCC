namespace BuffetRental.DTOs
{
    public class ItemResponseDto
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public int RentedQuantity { get; set; }
        public int AvailableQuantity => TotalStock - RentedQuantity;
        public decimal DailyRate { get; set; }
        public string? Description { get; set; }
    }
}
