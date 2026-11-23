using System.ComponentModel.DataAnnotations;
using ElearningMvc.Common.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElearningMvc.Models.InputModels;

public class CourseInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kursun başlığı mütləqdir.")]
    [StringLength(200, ErrorMessage = "Başlıq 200 simvoldan çox ola bilməz.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kurs haqqında məlumat mütləqdir.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Qiymət daxil edilməlidir.")]
    [Range(0, 10000, ErrorMessage = "Qiymət 0 ilə 10000 AZN arasında olmalıdır.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Müddət (saat) daxil edilməlidir.")]
    [Range(1, 1000, ErrorMessage = "Müddət 1 ilə 1000 saat arasında olmalıdır.")]
    public int DurationHours { get; set; }

    public string? ExistingImageUrl { get; set; }
    [AllowedImage]
    public IFormFile? ImageFile { get; set; }

    [Range(1.0, 5.0, ErrorMessage = "Reytinq 1.0 ilə 5.0 arasında olmalıdır.")]
    public double Rating { get; set; } = 5.0;

    public bool IsPopular { get; set; } = true;

    public bool IsPublished { get; set; } = true;

    public bool HasCertificate { get; set; } = true;

    [Required(ErrorMessage = "Format mütləqdir.")]
    [StringLength(50, ErrorMessage = "Format 50 simvoldan çox ola bilməz.")]
    public string Format { get; set; } = "Onlayn";

    [Required(ErrorMessage = "Bu mətn mütləqdir.")]
    [StringLength(200, ErrorMessage = "Mətn 200 simvoldan çox ola bilməz.")]
    public string AccessText { get; set; } = "Tam kurs və ömürlük giriş";

    [Range(1, int.MaxValue, ErrorMessage = "Kateqoriya seçilməlidir.")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Müəllim seçilməlidir.")]
    public int InstructorId { get; set; }

    public IEnumerable<SelectListItem>? AvailableCategories { get; set; }
    public IEnumerable<SelectListItem>? AvailableInstructors { get; set; }
}
