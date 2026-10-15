using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BuffetRental.DTOs
{
    public class ClienteCreateDto : IValidatableObject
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

        public DateOnly? DataNascimento { get; set; }

        public string? Observacao { get; set; }

        // Campos de endereço da tela
        public string? Cep { get; set; }

        public string? Logradouro { get; set; }

        public string? Numero { get; set; }

        public string? Complemento { get; set; }

        public string? Cidade { get; set; }

        public string? Estado { get; set; }

        public string? EnderecoCliente { get; set; }

        public string ObterEnderecoFormatado()
        {
            if (!string.IsNullOrWhiteSpace(EnderecoCliente))
            {
                return EnderecoCliente.Trim();
            }

            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(Logradouro))
            {
                var street = Logradouro.Trim();
                if (!string.IsNullOrWhiteSpace(Numero))
                {
                    street += $", {Numero.Trim()}";
                }
                if (!string.IsNullOrWhiteSpace(Complemento))
                {
                    street += $" - {Complemento.Trim()}";
                }
                parts.Add(street);
            }

            if (!string.IsNullOrWhiteSpace(Cidade) && !string.IsNullOrWhiteSpace(Estado))
            {
                parts.Add($"{Cidade.Trim()} - {Estado.Trim().ToUpperInvariant()}");
            }

            if (!string.IsNullOrWhiteSpace(Cep))
            {
                var cleanCep = Regex.Replace(Cep, @"\D", "");
                parts.Add($"CEP {cleanCep}");
            }

            return parts.Count > 0 ? string.Join(", ", parts) : string.Empty;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var cleanCpf = string.IsNullOrWhiteSpace(Cpf) ? null : Regex.Replace(Cpf, @"\D", "");
            var cleanCnpj = string.IsNullOrWhiteSpace(Cnpj) ? null : Regex.Replace(Cnpj, @"\D", "");

            // Regra de exclusividade de documento: CPF ou CNPJ obrigatório, mas não ambos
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
