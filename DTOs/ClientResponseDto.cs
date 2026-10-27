using BuffetRental.Models.Entities;

namespace BuffetRental.DTOs
{
    public class ClientResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Cpf { get; set; }
        public string? Cnpj { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }

        public static ClientResponseDto FromEntity(Client client)
        {
            return new ClientResponseDto
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Cpf = client.Cpf,
                Cnpj = client.Cnpj,
                BirthDate = client.BirthDate,
                Notes = client.Notes,
                Address = client.Address
            };
        }
    }
}
