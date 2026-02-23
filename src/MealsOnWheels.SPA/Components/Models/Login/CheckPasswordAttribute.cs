using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MealsOnWheels.SPA.Components.Models.Login
{
    public class CheckPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var password = value as string;

            if (string.IsNullOrEmpty(password))
            {
                return ValidationResult.Success; // or handle it differently
            }
            var (valid, message) = ContainAtLeastThreeCriteria(password);

            if (!valid)
            {
                return new ValidationResult(message);
            }
            return ValidationResult.Success;
        }

        private (bool, string) ContainAtLeastThreeCriteria(string password)
        {
            int criteriaMet = 0;
            string message = string.Empty;
            // Check for uppercase letters
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                criteriaMet++;
                message = $"{message} upper case (A-Z),";
            }

            // Check for lowercase letters
            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                criteriaMet++;
                message = $"{message} lower case (a-z),";
            }

            // Check for special characters
            if (!Regex.IsMatch(password, @"[!@#$%^&*+-]"))
            {
                criteriaMet++;
                message = $"{message} special character (e.g. !@#$%^&*+-)";
            }

            if (criteriaMet > 0)
            {
                message = $"Password must include at least one {message}";
                return (false, message);
            }
            return (true, message);
        }
    }
}