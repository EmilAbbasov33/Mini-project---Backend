using System.ComponentModel.DataAnnotations;
using ElearningMvc.Common.Validation;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Models.InputModels;

public class CategoryInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kateqoriya adı mütləqdir.")]
    [StringLength(100, ErrorMessage = "Kateqoriya adı 100 simvoldan çox ola bilməz.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Təsvir 1000 simvoldan çox ola bilməz.")]
    public string? Description { get; set; }

    public string? ExistingImageUrl { get; set; }
    [AllowedImage]
    public IFormFile? ImageFile { get; set; }
    public bool IsActive { get; set; } = true;
}
