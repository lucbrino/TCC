using System.ComponentModel.DataAnnotations;

namespace BuffetRental.DTOs
{
    public class ItemUpdateDto
    {
        [Required(ErrorMessage = "O código do item é obrigatório.")]
        [StringLength(50, ErrorMessage = "O código deve ter no máximo 50 caracteres.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome do item é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria do item é obrigatória.")]
        [StringLength(100, ErrorMessage = "A categoria deve ter no máximo 100 caracteres.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "O estoque total é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "O estoque total não pode ser negativo.")]
        public int TotalStock { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quantidade alugada não pode ser negativa.")]
        public int RentedQuantity { get; set; }

        [Required(ErrorMessage = "O valor da diária é obrigatório.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "O valor da diária deve ser maior que zero.")]
        public decimal DailyRate { get; set; }

        [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
        public string? Description { get; set; }
    }
}
