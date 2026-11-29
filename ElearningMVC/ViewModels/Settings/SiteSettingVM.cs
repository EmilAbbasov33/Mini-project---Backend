using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.ViewModels.Settings;

public class SiteSettingVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Sayt adı mütləqdir.")]
    [StringLength(100, ErrorMessage = "Sayt adı 100 simvoldan çox ola bilməz.")]
    public string SiteName { get; set; } = string.Empty;

    public string? ExistingLogoUrl { get; set; }

    [AllowedImage]
    public IFormFile? LogoFile { get; set; }

    public bool RemoveLogo { get; set; }

    [Required(ErrorMessage = "Ünvan mütləqdir.")]
    [StringLength(200, ErrorMessage = "Ünvan 200 simvoldan çox ola bilməz.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon mütləqdir.")]
    [StringLength(50, ErrorMessage = "Telefon 50 simvoldan çox ola bilməz.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email mütləqdir.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    [StringLength(100, ErrorMessage = "Email 100 simvoldan çox ola bilməz.")]
    public string Email { get; set; } = string.Empty;

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? TwitterUrl { get; set; }

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? FacebookUrl { get; set; }

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? YoutubeUrl { get; set; }

    [SafeUrl]
    [StringLength(500, ErrorMessage = "Link 500 simvoldan çox ola bilməz.")]
    public string? LinkedinUrl { get; set; }

    // About block fields (for Task 6 & 7)
    [Required(ErrorMessage = "Haqqımızda başlığı mütləqdir.")]
    [StringLength(200, ErrorMessage = "Başlıq 200 simvoldan çox ola bilməz.")]
    public string AboutTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Haqqımızda mətni mütləqdir.")]
    [StringLength(2000, ErrorMessage = "Mətn 2000 simvoldan çox ola bilməz.")]
    public string AboutText { get; set; } = string.Empty;

    public string? ExistingAboutImageUrl { get; set; }

    [AllowedImage]
    public IFormFile? AboutImageFile { get; set; }

    [Required(ErrorMessage = "Haqqımızda bəndləri mütləqdir.")]
    [StringLength(2000, ErrorMessage = "Bəndlər 2000 simvoldan çox ola bilməz.")]
    public string AboutPoints { get; set; } = string.Empty;
}
