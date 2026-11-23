using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Models.InputModels;

public class RoleInputModel
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "Rol adı mütləqdir.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Rol adı 2 ilə 50 simvol arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Təsvir 1000 simvoldan çox ola bilməz.")]
    public string? Description { get; set; }
}
