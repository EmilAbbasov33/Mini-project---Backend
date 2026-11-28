using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Helpers.Validation;

/// <summary>Validates an optional <see cref="IFormFile"/> property with <see cref="ImageFileValidator"/>.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AllowedImageAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
            return ValidationResult.Success;

        var error = ImageFileValidator.Validate(file);
        return error == null ? ValidationResult.Success : new ValidationResult(error, [validationContext.MemberName!]);
    }
}
