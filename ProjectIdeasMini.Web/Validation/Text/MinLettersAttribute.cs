using System.ComponentModel.DataAnnotations;

namespace ProjectIdeasMini.Web.Validation.Text
{
    // Собствен атрибут: текстът трябва да съдържа поне зададен брой букви
    // (кирилица или латиница), за да не се приемат заглавия само от цифри и символи.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class MinLettersAttribute : ValidationAttribute
    {
        public MinLettersAttribute(int minLetters)
        {
            MinLetters = minLetters;
            ErrorMessage = "Полето „{0}“ трябва да съдържа поне {1} букви.";
        }

        public int MinLetters { get; }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(ErrorMessageString, name, MinLetters);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Празната стойност се проверява от [Required].
            if (value is not string text || string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Success;
            }

            var letters = text.Count(char.IsLetter);
            if (letters >= MinLetters)
            {
                return ValidationResult.Success;
            }

            var displayName = validationContext.DisplayName ?? validationContext.MemberName ?? "Полето";
            return new ValidationResult(
                FormatErrorMessage(displayName),
                validationContext.MemberName is null ? null : new[] { validationContext.MemberName });
        }
    }
}
