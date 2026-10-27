namespace BuffetRental.DTOs
{
    public class InvoiceGenerateRequestDto
    {
        public DateOnly? DueDate { get; set; }
        public string? Notes { get; set; }
    }
}
