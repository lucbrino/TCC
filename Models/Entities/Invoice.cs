using BuffetRental.Models.Enums;

namespace BuffetRental.Models.Entities
{
    public class Invoice
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public long QuoteId { get; set; }
        public Quote? Quote { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public DateOnly DueDate { get; set; }
        public DateTime? PaidAt { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Open;
        public string? Notes { get; set; }
    }
}
