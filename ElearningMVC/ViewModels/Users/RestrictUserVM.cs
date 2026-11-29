using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Users;

/// <summary>The form an admin fills in to freeze or ban an account.</summary>
public class RestrictUserVM : IValidatableObject
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    public RestrictionType Type { get; set; } = RestrictionType.Freeze;

    /// <summary>1, 7 or 30 days; 0 means the admin picked a date in <see cref="Until"/>.</summary>
    public int DurationDays { get; set; } = 7;

    [DataType(DataType.Date)]
    public DateTime? Until { get; set; }

    [Required(ErrorMessage = "Səbəbi yazın.")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Səbəb 3 ilə 300 simvol arasında olmalıdır.")]
    public string? Reason { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Type == RestrictionType.Ban)
        {
            yield break;
        }

        if (DurationDays is not (0 or 1 or 7 or 30))
        {
            yield return new ValidationResult("Dondurma müddətini seçin.", [nameof(DurationDays)]);
            yield break;
        }

        if (DurationDays == 0)
        {
            if (Until is null)
            {
                yield return new ValidationResult("Tarixi seçin.", [nameof(Until)]);
            }
            else if (Until.Value.Date <= DateTime.UtcNow.Date)
            {
                yield return new ValidationResult("Tarix sabahdan və ya daha sonra olmalıdır.", [nameof(Until)]);
            }
            else if (Until.Value.Date > DateTime.UtcNow.Date.AddYears(1))
            {
                yield return new ValidationResult("Dondurma ən çox 1 il ola bilər. Daha uzun müddət üçün Ban seçin.", [nameof(Until)]);
            }
        }
    }
}