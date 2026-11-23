using System.ComponentModel.DataAnnotations;
using ElearningMvc.Common.Validation;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Models.InputModels;

public class InstructorInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad və Soyad mütləqdir.")]
    [StringLength(100, ErrorMessage = "Ad və Soyad 100 simvoldan çox ola bilməz.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vəzifə/İxtisas mütləqdir.")]
    [StringLength(100, ErrorMessage = "Vəzifə 100 simvoldan çox ola bilməz.")]
    public string Designation { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Bioqrafiya 2000 simvoldan çox ola bilməz.")]
    public string? Bio { get; set; }

    public string? ExistingImageUrl { get; set; }
    [AllowedImage]
    public IFormFile? ImageFile { get; set; }

    [Url(ErrorMessage = "Düzgün link daxil edin."), StringLength(500)]
    public string? FacebookUrl { get; set; }

    [Url(ErrorMessage = "Düzgün link daxil edin."), StringLength(500)]
    public string? TwitterUrl { get; set; }

    [Url(ErrorMessage = "Düzgün link daxil edin."), StringLength(500)]
    public string? InstagramUrl { get; set; }

    public bool ShowOnHomePage { get; set; } = true;
}
