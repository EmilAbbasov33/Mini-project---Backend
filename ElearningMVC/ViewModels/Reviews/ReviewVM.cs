using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.ViewModels.Reviews;

/// <summary>The "rate and review this course" form.</summary>
public class ReviewVM
{
    public int CourseId { get; set; }

    [Range(1, 5, ErrorMessage = "Qiymətləndirmə 1 ilə 5 arasında seçilməlidir.")]
    [Display(Name = "Qiymətləndirmə")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Rəy mətni yazılmalıdır.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Rəy 5 ilə 1000 simvol arasında olmalıdır.")]
    [Display(Name = "Rəyiniz")]
    public string Comment { get; set; } = string.Empty;
}
