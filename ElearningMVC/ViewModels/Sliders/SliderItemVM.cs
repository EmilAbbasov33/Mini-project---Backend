using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.ViewModels.Sliders;

public class SliderItemVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Alt başlıq mütləqdir.")]
    [StringLength(100, ErrorMessage = "Alt başlıq 100 simvoldan çox ola bilməz.")]
    public string Subtitle { get; set; } = null!;

    [Required(ErrorMessage = "Əsas başlıq mütləqdir.")]
    [StringLength(200, ErrorMessage = "Başlıq 200 simvoldan çox ola bilməz.")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Mətn mütləqdir.")]
    [StringLength(500, ErrorMessage = "Mətn 500 simvoldan çox ola bilməz.")]
    public string Text { get; set; } = null!;

    public string? ExistingImageUrl { get; set; }

    [AllowedImage]
    public IFormFile? ImageFile { get; set; }

    [Required(ErrorMessage = "Əsas düymə mətni mütləqdir.")]
    [StringLength(100, ErrorMessage = "Düymə mətni 100 simvoldan çox ola bilməz.")]
    public string PrimaryButtonText { get; set; } = null!;

    [Required(ErrorMessage = "Əsas düymə linki mütləqdir.")]
    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string PrimaryButtonUrl { get; set; } = null!;

    [StringLength(100, ErrorMessage = "Düymə mətni 100 simvoldan çox ola bilməz.")]
    public string? SecondaryButtonText { get; set; }

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? SecondaryButtonUrl { get; set; }

    public bool SecondaryButtonGuestsOnly { get; set; }

    public int DisplayOrder { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
