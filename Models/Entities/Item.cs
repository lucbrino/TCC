namespace BuffetRental.Models.Entities
{
    public class Item
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public int RentedQuantity { get; set; } = 0;
        public decimal DailyRate { get; set; }
        public string? Description { get; set; }
    }
}
