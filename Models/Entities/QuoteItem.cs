namespace BuffetRental.Models.Entities
{
    public class QuoteItem
    {
        public long Id { get; set; }
        public long QuoteId { get; set; }
        public Quote? Quote { get; set; }
        public long ItemId { get; set; }
        public Item? Item { get; set; }
        public int Quantity { get; set; }
        public decimal DailyRate { get; set; }
        public decimal Subtotal { get; set; }
    }
}
