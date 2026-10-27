using BuffetRental.Models.Enums;

namespace BuffetRental.DTOs
{
    public class QuoteResponseDto
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public long ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string? EventName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int Days { get; set; }
        public decimal RentalSubtotal { get; set; }
        public decimal Freight { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public QuoteStatus Status { get; set; }
        public string StatusDescription => Status switch
        {
            QuoteStatus.Pending => "Pendente",
            QuoteStatus.Approved => "Aprovado",
            QuoteStatus.Rejected => "Recusado",
            QuoteStatus.Invoiced => "Faturado",
            _ => Status.ToString()
        };
        public DateTime CreatedAt { get; set; }
        public List<QuoteItemResponseDto> Items { get; set; } = new();
    }
}
