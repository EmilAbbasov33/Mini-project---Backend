using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Features;

public class FeatureCardVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "İkon seçilməlidir.")]
    public int? FeatureIconId { get; set; }

    [Required(ErrorMessage = "Başlıq mütləqdir.")]
    [StringLength(100, ErrorMessage = "Başlıq 100 simvoldan çox ola bilməz.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mətn mütləqdir.")]
    [StringLength(300, ErrorMessage = "Mətn 300 simvoldan çox ola bilməz.")]
    public string Text { get; set; } = string.Empty;

    public int DisplayOrder { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
