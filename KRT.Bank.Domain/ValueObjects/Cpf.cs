using KRT.Bank.Domain.Exceptions;

namespace KRT.Bank.Domain.ValueObjects
{
    public sealed class Cpf : IEquatable<Cpf>
    {
        public string Value { get; }

        public Cpf(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("CPF não informado");

            var cleanedCpf = CleanCpf(value);

            if (!IsValid(cleanedCpf))
                throw new DomainException("CPF inválido");

            Value = cleanedCpf;
        }

        public static string CleanCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return string.Empty;

            return cpf.Trim()
                .Replace(".", "")
                .Replace("-", "")
                .Replace("/", "")
                .Replace(" ", "");
        }

        public static bool IsValidCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            var cleanedCpf = CleanCpf(cpf);

            if (cleanedCpf.Length != 11 || cleanedCpf.All(c => c == cleanedCpf[0]))
                return false;

            int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cleanedCpf.Substring(0, 9);
            int soma = tempCpf.Select((t, i) => int.Parse(t.ToString()) * multiplicador1[i]).Sum();

            int resto = soma % 11;
            int digito = resto < 2 ? 0 : 11 - resto;

            tempCpf += digito;
            soma = tempCpf.Select((t, i) => int.Parse(t.ToString()) * multiplicador2[i]).Sum();

            resto = soma % 11;
            digito = resto < 2 ? 0 : 11 - resto;

            return cleanedCpf.EndsWith($"{tempCpf[9]}{digito}");
        }

        private static bool IsValid(string cpf) => IsValidCpf(cpf);

        public override string ToString() => Value;

        public override bool Equals(object? obj) => Equals(obj as Cpf);

        public bool Equals(Cpf? other) => other?.Value == Value;

        public override int GetHashCode() => Value.GetHashCode();

        public static implicit operator string(Cpf cpf) => cpf.Value;
    }
}

