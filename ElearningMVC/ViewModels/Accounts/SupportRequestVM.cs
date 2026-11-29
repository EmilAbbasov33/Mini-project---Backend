using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Accounts;

public class SupportRequestVM : IValidatableObject
{
    [Required(ErrorMessage = "Mövzu seçin.")]
    public string Topic { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Başlıq 150 simvoldan çox ola bilməz.")]
    public string? CustomSubject { get; set; }

    [Required(ErrorMessage = "Mesajınızı daxil edin.")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "Mesaj ən az 5 simvol olmalıdır.")]
    public string Message { get; set; } = string.Empty;

    /// <summary>The subject that is stored: the chosen preset or the user's own title.</summary>
    public string Subject => Topic == SupportTopics.Other ? (CustomSubject ?? string.Empty).Trim() : Topic;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Topic == SupportTopics.Other)
        {
            if (Subject.Length < 3)
            {
                yield return new ValidationResult("Başlığı ən az 3 simvolla yazın.", [nameof(CustomSubject)]);
            }
        }
        else if (!string.IsNullOrEmpty(Topic) && !SupportTopics.Presets.Contains(Topic))
        {
            yield return new ValidationResult("Siyahıdan mövzu seçin.", [nameof(Topic)]);
        }
    }
}