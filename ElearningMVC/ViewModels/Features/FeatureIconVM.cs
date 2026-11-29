using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Features;

/// <summary>Uploading a new icon into the library.</summary>
public class FeatureIconVM
{
    [Required(ErrorMessage = "İkonun adı mütləqdir.")]
    [StringLength(100, ErrorMessage = "Ad 100 simvoldan çox ola bilməz.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şəkil seçilməlidir.")]
    [AllowedImage]
    public IFormFile? ImageFile { get; set; }
}