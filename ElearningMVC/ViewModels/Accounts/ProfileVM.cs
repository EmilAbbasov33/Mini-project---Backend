using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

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

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Occupation == OccupationStatus.Working && string.IsNullOrWhiteSpace(JobTitle))
        {
            yield return new ValidationResult("İşləyirsinizsə, vəzifənizi yazın.", [nameof(JobTitle)]);
        }
    }
}
