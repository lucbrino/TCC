using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BuffetRental.DTOs
{
    public class ClientUpdateDto : IValidatableObject
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [RegularExpression(@"^[^@]+@[^@]+\.[^@]+$", ErrorMessage = "Formato de e-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O celular é obrigatório.")]
        [RegularExpression(@"^\+?[0-9]{8,15}$", ErrorMessage = "O celular deve conter entre 8 e 15 dígitos numéricos (com '+' internacional opcional).")]
        public string Phone { get; set; } = string.Empty;

        public string? Cpf { get; set; }
        public string? Cnpj { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Notes { get; set; }
        public string? ZipCode { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Complement { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Address { get; set; }

        public string GetFormattedAddress()
        {
            if (!string.IsNullOrWhiteSpace(Address))
            {
                return Address.Trim();
            }

            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(Street))
            {
                var formattedStreet = Street.Trim();
                if (!string.IsNullOrWhiteSpace(Number))
                {
                    formattedStreet += $", {Number.Trim()}";
                }
                if (!string.IsNullOrWhiteSpace(Complement))
                {
                    formattedStreet += $" - {Complement.Trim()}";
                }
                parts.Add(formattedStreet);
            }

            var cityState = new List<string>();
            if (!string.IsNullOrWhiteSpace(City))
            {
                cityState.Add(City.Trim());
            }
            if (!string.IsNullOrWhiteSpace(State))
            {
                cityState.Add(State.Trim());
            }

            if (cityState.Count > 0)
            {
                parts.Add(string.Join("/", cityState));
            }

            if (!string.IsNullOrWhiteSpace(ZipCode))
            {
                var cleanZip = Regex.Replace(ZipCode, @"\D", "");
                if (cleanZip.Length == 8)
                {
                    parts.Add($"CEP: {cleanZip.Insert(5, "-")}");
                }
                else
                {
                    parts.Add($"CEP: {ZipCode.Trim()}");
                }
            }

            return parts.Count > 0 ? string.Join(" | ", parts) : string.Empty;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var hasCpf = !string.IsNullOrWhiteSpace(Cpf);
            var hasCnpj = !string.IsNullOrWhiteSpace(Cnpj);

            if (!hasCpf && !hasCnpj)
            {
                yield return new ValidationResult(
                    "É obrigatório informar o CPF (Pessoa Física) ou o CNPJ (Pessoa Jurídica).",
                    new[] { nameof(Cpf), nameof(Cnpj) });
            }

            if (hasCpf && hasCnpj)
            {
                yield return new ValidationResult(
                    "Informe apenas um documento: CPF ou CNPJ, não ambos.",
                    new[] { nameof(Cpf), nameof(Cnpj) });
            }

            if (hasCpf)
            {
                var cleanCpf = Regex.Replace(Cpf!, @"\D", "");
                if (cleanCpf.Length != 11)
                {
                    yield return new ValidationResult(
                        "O CPF deve conter exatamente 11 dígitos numéricos.",
                        new[] { nameof(Cpf) });
                }
            }

            if (hasCnpj)
            {
                var cleanCnpj = Regex.Replace(Cnpj!, @"\D", "");
                if (cleanCnpj.Length != 14)
                {
                    yield return new ValidationResult(
                        "O CNPJ deve conter exatamente 14 dígitos numéricos.",
                        new[] { nameof(Cnpj) });
                }
            }

            if (BirthDate.HasValue && BirthDate.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult(
                    "A data de nascimento/fundação não pode ser uma data futura.",
                    new[] { nameof(BirthDate) });
            }
        }
    }
}
