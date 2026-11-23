using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Models.InputModels;

public class FeatureCardInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "İkon sinfi mütləqdir.")]
    [RegularExpression(@"^[a-z0-9 -]+$", ErrorMessage = "İkon sinfi yalnız kiçik hərflər, rəqəmlər, boşluq və defisdən ibarət ola bilər (məsələn: fa-graduation-cap).")]
    [StringLength(50, ErrorMessage = "İkon sinfi 50 simvoldan çox ola bilməz.")]
    public string IconClass { get; set; } = string.Empty;

    [Required(ErrorMessage = "Başlıq mütləqdir.")]
    [StringLength(100, ErrorMessage = "Başlıq 100 simvoldan çox ola bilməz.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mətn mütləqdir.")]
    [StringLength(300, ErrorMessage = "Mətn 300 simvoldan çox ola bilməz.")]
    public string Text { get; set; } = string.Empty;

    public int DisplayOrder { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
