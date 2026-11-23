using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Models.InputModels;

public class ContactMessageInputModel
{
    [Required(ErrorMessage = "Adınızı daxil edin.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad ən az 2 simvol olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email ünvanınızı daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email formatı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mövzunu daxil edin.")]
    [StringLength(150, ErrorMessage = "Mövzu 150 simvoldan çox ola bilməz.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesajınızı daxil edin.")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "Mesaj ən az 5 simvol olmalıdır.")]
    public string Message { get; set; } = string.Empty;
}
