using BuffetRental.Models.Enums;

namespace BuffetRental.DTOs
{
    public class InvoiceResponseDto
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public long QuoteId { get; set; }
        public string QuoteNumber { get; set; } = string.Empty;
        public long ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime? PaidAt { get; set; }
        public InvoiceStatus Status { get; set; }
        public string StatusDescription => Status switch
        {
            InvoiceStatus.Open => "Aberta",
            InvoiceStatus.Paid => "Paga",
            InvoiceStatus.Cancelled => "Cancelada",
            _ => Status.ToString()
        };
        public string? Notes { get; set; }
    }
}
