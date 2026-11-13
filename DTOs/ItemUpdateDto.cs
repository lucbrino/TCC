using System.ComponentModel.DataAnnotations;

namespace BuffetRental.DTOs
{
    public class ItemUpdateDto : ItemCreateDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade alugada não pode ser negativa.")]
        public int RentedQuantity { get; set; }
    }
}
