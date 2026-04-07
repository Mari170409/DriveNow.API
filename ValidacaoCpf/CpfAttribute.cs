using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace DriveNow.API.ValidacaoCpf
{

        public class CpfAttribute : ValidationAttribute
        {
            // O .NET chama este método automaticamente para validar a propriedade
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                var cpf = value as string;


                if (string.IsNullOrWhiteSpace(cpf))
                {
                    return new ValidationResult("CPF é obrigatório.");
                }


                if (!ValidarCpfMatematico(cpf))
                {
                    return new ValidationResult("CPF inválido.");
                }

                return ValidationResult.Success;
            }

            private bool ValidarCpfMatematico(string cpf)
            {
                // Remove caracteres não numéricos
                cpf = new string(cpf.Where(char.IsDigit).ToArray());

                if (cpf.Length != 11) return false;

                // Impede CPFs com todos os números iguais (ex: 111.111.111-11)
                if (cpf.All(c => c == cpf[0])) return false;

                // Aqui entraria o cálculo dos dígitos verificadores
                return true;
            }
        }
}
