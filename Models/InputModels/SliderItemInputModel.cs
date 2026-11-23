using System.ComponentModel.DataAnnotations;
using ElearningMvc.Common.Validation;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Models.InputModels;

public class SliderItemInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Alt başlıq mütləqdir.")]
    [StringLength(100, ErrorMessage = "Alt başlıq 100 simvoldan çox ola bilməz.")]
    public string Subtitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Əsas başlıq mütləqdir.")]
    [StringLength(200, ErrorMessage = "Başlıq 200 simvoldan çox ola bilməz.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mətn mütləqdir.")]
    [StringLength(500, ErrorMessage = "Mətn 500 simvoldan çox ola bilməz.")]
    public string Text { get; set; } = string.Empty;

    public string? ExistingImageUrl { get; set; }

    [AllowedImage]
    public IFormFile? ImageFile { get; set; }

    [Required(ErrorMessage = "Əsas düymə mətni mütləqdir.")]
    [StringLength(100, ErrorMessage = "Düymə mətni 100 simvoldan çox ola bilməz.")]
    public string PrimaryButtonText { get; set; } = string.Empty;

    [Required(ErrorMessage = "Əsas düymə linki mütləqdir.")]
    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string PrimaryButtonUrl { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Düymə mətni 100 simvoldan çox ola bilməz.")]
    public string? SecondaryButtonText { get; set; }

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? SecondaryButtonUrl { get; set; }

    public bool SecondaryButtonGuestsOnly { get; set; }

    public int DisplayOrder { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
