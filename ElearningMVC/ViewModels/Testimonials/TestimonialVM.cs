using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ElearningMvc.ViewModels.Testimonials;

public class TestimonialVM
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

    public bool IsActive { get; set; } = true;

    /// <summary>Create only: the approved course review this testimonial was picked from (its author's photo is reused).</summary>
    public int? SourceReviewId { get; set; }
}
