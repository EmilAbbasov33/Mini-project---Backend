using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElearningMvc.ViewModels.Courses;

public class CourseVM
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

    /// <summary>Display only: the course rating is calculated from approved reviews.</summary>
    public double Rating { get; set; }

    public bool IsPopular { get; set; } = true;

    public bool IsPublished { get; set; } = true;

    public bool HasCertificate { get; set; } = true;

    [Required(ErrorMessage = "Format mütləqdir.")]
    [StringLength(50, ErrorMessage = "Format 50 simvoldan çox ola bilməz.")]
    public string Format { get; set; } = "Onlayn";

    [Range(1, int.MaxValue, ErrorMessage = "Kateqoriya seçilməlidir.")]
    public int CategoryId { get; set; }

    [MinLength(1, ErrorMessage = "Ən azı bir təlimçi seçilməlidir.")]
    public List<int> InstructorIds { get; set; } = [];

    /// <summary>Display only: enrollment counts shown on the edit page and preview card.</summary>
    public int EnrollmentCount { get; set; }
    public int StudentCount { get; set; }

    public IEnumerable<SelectListItem>? AvailableCategories { get; set; }
    public IEnumerable<SelectListItem>? AvailableInstructors { get; set; }
}
