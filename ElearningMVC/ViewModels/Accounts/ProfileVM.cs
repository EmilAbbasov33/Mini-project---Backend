using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ElearningMvc.ViewModels.Accounts;

public class ProfileVM : IValidatableObject
{
    [Required(ErrorMessage = "Ad və Soyad daxil edilməlidir.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad və Soyad ən az 3 simvol olmalıdır.")]
    [Display(Name = "Ad və Soyad")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Shown read-only; always reloaded from the account, never taken from the form.</summary>
    public string? Email { get; set; }

    /// <summary>Current picture; always reloaded from the account, never taken from the form.</summary>
    public string? ExistingImageUrl { get; set; }

    [AllowedImage]
    [Display(Name = "Profil şəkli")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Mövcud şəkli sil")]
    public bool RemoveImage { get; set; }

    [EnumDataType(typeof(OccupationStatus))]
    [Display(Name = "Məşğuliyyət")]
    public OccupationStatus Occupation { get; set; }

    [StringLength(100, ErrorMessage = "Vəzifə 100 simvoldan çox ola bilməz.")]
    [Display(Name = "Vəzifə")]
    public string? JobTitle { get; set; }

    [Display(Name = "Doğum tarixi")]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; set; }

    [EnumDataType(typeof(Gender))]
    [Display(Name = "Cins")]
    public Gender Gender { get; set; }

    /// <summary>Enrolled courses; always reloaded from the account, never taken from the form.</summary>
    [BindNever]
    public IReadOnlyList<ProfileCourseVM> Courses { get; set; } = [];

    /// <summary>Requests sent to the admins; always reloaded from the account, never taken from the form.</summary>
    [BindNever]
    public IReadOnlyList<ProfileRequestVM> Requests { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // One day of slack so a birthday "today" is accepted in every time zone.
        if (BirthDate is { } birth && (birth < new DateOnly(1920, 1, 1) || birth > DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1)))
        {
            yield return new ValidationResult("Doğum tarixi 01.01.1920 ilə bu gün arasında olmalıdır.", [nameof(BirthDate)]);
        }

        if (Occupation == OccupationStatus.Working && string.IsNullOrWhiteSpace(JobTitle))
        {
            yield return new ValidationResult("İşləyirsinizsə, vəzifənizi yazın.", [nameof(JobTitle)]);
        }
    }
}
