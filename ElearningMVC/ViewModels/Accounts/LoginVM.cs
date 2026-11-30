using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Accounts;

public class LoginVM
{
    [Required(ErrorMessage = "Email daxil edilməlidir.")]
    [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Şifrə daxil edilməlidir.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Məni xatırla")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
