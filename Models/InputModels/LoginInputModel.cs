using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Models.InputModels;

public class LoginInputModel
{
    [Required(ErrorMessage = "Email daxil edilməlidir.")]
    [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrə daxil edilməlidir.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Məni xatırla")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
