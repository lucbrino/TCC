using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BuffetRental.DTOs
{
    public class ClienteUpdateDto : IValidatableObject
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [RegularExpression(@"^[^@]+@[^@]+\.[^@]+$", ErrorMessage = "Formato de e-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O celular é obrigatório.")]
        [RegularExpression(@"^\+?[0-9]{8,15}$", ErrorMessage = "O celular deve conter entre 8 e 15 dígitos numéricos (com '+' internacional opcional).")]
        public string Celular { get; set; } = string.Empty;

        public string? Cpf { get; set; }

        public string? Cnpj { get; set; }

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        public DateOnly? DataNascimento { get; set; }

        public string? Observacao { get; set; }

        // Campos de endereço (obrigatórios)
        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "O CEP deve conter exatamente 8 dígitos numéricos.")]
        public string Cep { get; set; } = string.Empty;

        [Required(ErrorMessage = "O logradouro é obrigatório.")]
        [StringLength(200, ErrorMessage = "O logradouro deve ter no máximo 200 caracteres.")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "O número é obrigatório.")]
        [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
        public string Numero { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O complemento deve ter no máximo 100 caracteres.")]
        public string? Complemento { get; set; }

        [Required(ErrorMessage = "A cidade é obrigatória.")]
        [StringLength(100, ErrorMessage = "A cidade deve ter no máximo 100 caracteres.")]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "O estado (UF) é obrigatório.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "O estado deve conter a sigla UF de 2 caracteres (ex: SP, RJ).")]
        public string Estado { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var cleanCpf = string.IsNullOrWhiteSpace(Cpf) ? null : Regex.Replace(Cpf, @"\D", "");
            var cleanCnpj = string.IsNullOrWhiteSpace(Cnpj) ? null : Regex.Replace(Cnpj, @"\D", "");

            // Regra de exclusividade de documento
            if (string.IsNullOrEmpty(cleanCpf) && string.IsNullOrEmpty(cleanCnpj))
            {
                yield return new ValidationResult(
                    "É obrigatório informar o CPF ou o CNPJ do cliente.",
                    new[] { nameof(Cpf), nameof(Cnpj) }
                );
            }

            if (!string.IsNullOrEmpty(cleanCpf) && !string.IsNullOrEmpty(cleanCnpj))
            {
                yield return new ValidationResult(
                    "Não é permitido cadastrar CPF e CNPJ simultaneamente. Informe apenas um documento.",
                    new[] { nameof(Cpf), nameof(Cnpj) }
                );
            }

            if (!string.IsNullOrEmpty(cleanCpf) && !Regex.IsMatch(cleanCpf, @"^[0-9]{11}$"))
            {
                yield return new ValidationResult(
                    "O CPF deve conter exatamente 11 dígitos numéricos.",
                    new[] { nameof(Cpf) }
                );
            }

            if (!string.IsNullOrEmpty(cleanCnpj) && !Regex.IsMatch(cleanCnpj, @"^[0-9]{14}$"))
            {
                yield return new ValidationResult(
                    "O CNPJ deve conter exatamente 14 dígitos numéricos.",
                    new[] { nameof(Cnpj) }
                );
            }

            if (DataNascimento.HasValue && DataNascimento.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult(
                    "A data de nascimento não pode ser uma data futura.",
                    new[] { nameof(DataNascimento) }
                );
            }
        }
    }
}
