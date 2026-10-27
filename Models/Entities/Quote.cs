using BuffetRental.Models.Enums;

namespace BuffetRental.Models.Entities
{
    public class Quote
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public long ClientId { get; set; }
        public Client? Client { get; set; }
        public string? EventName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int Days { get; set; }
        public decimal Freight { get; set; } = 0m;
        public decimal Discount { get; set; } = 0m;
        public decimal TotalAmount { get; set; }
        public QuoteStatus Status { get; set; } = QuoteStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<QuoteItem> Items { get; set; } = new();
        public Invoice? Invoice { get; set; }
    }
}
