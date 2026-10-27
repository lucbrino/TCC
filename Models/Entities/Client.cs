namespace BuffetRental.Models.Entities
{
    public class Client
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Cpf { get; set; }
        public string? Cnpj { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
    }
}
