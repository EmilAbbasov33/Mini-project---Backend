using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Accounts;

public class ChangePasswordVM
{
    [Required(ErrorMessage = "Cari şifrə daxil edilməlidir.")]
    [DataType(DataType.Password)]
    [Display(Name = "Cari şifrə")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifrə daxil edilməlidir.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvoldan ibarət olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifrə")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrə təkrarı daxil edilməlidir.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Daxil edilən şifrələr uyğun gəlmir.")]
    [Display(Name = "Şifrə təkrarı")]
    public string ConfirmPassword { get; set; } = string.Empty;
}