using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Models.InputModels;

public class RegisterInputModel
{
    [Required(ErrorMessage = "Ad və Soyad daxil edilməlidir.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad və Soyad ən az 3 simvol olmalıdır.")]
    [Display(Name = "Ad və Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email daxil edilməlidir.")]
    [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrə daxil edilməlidir.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvoldan ibarət olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifrə")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrə təkrarı daxil edilməlidir.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Daxil edilən şifrələr uyğun gəlmir.")]
    [Display(Name = "Şifrə təkrarı")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
