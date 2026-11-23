using System.ComponentModel.DataAnnotations;
using ElearningMvc.Common.Validation;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Models.InputModels;

public class TestimonialInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tələbənin adı mütləqdir.")]
    [StringLength(100, ErrorMessage = "Ad 100 simvoldan çox ola bilməz.")]
    public string ClientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vəzifə/Peşə mütləqdir.")]
    [StringLength(100, ErrorMessage = "Vəzifə 100 simvoldan çox ola bilməz.")]
    public string Profession { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rəy mütləqdir.")]
    [StringLength(1000, ErrorMessage = "Rəy 1000 simvoldan çox ola bilməz.")]
    public string Comment { get; set; } = string.Empty;

    public string? ExistingImageUrl { get; set; }
    [AllowedImage]
    public IFormFile? ImageFile { get; set; }

    [Range(1.0, 5.0, ErrorMessage = "Reytinq 1.0 ilə 5.0 arasında olmalıdır.")]
    public double Rating { get; set; } = 5.0;

    public bool IsActive { get; set; } = true;
}
