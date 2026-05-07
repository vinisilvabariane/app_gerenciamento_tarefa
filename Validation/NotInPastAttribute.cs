using System.ComponentModel.DataAnnotations;

namespace app_gerenciador_tarefa.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NotInPastAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime dueDate)
        {
            return ValidationResult.Success;
        }

        if (dueDate < DateTime.Today)
        {
            return new ValidationResult(ErrorMessage ?? "The dueDate cannot be in the past.");
        }

        return ValidationResult.Success;
    }
}
