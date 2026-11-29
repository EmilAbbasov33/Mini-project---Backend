using System.Linq.Expressions;

namespace ElearningMvc.Models.Entities;

public class Course : BaseEntity
{
    /// <summary>The single rule for "shown on the site": published and in an active category.</summary>
    public static readonly Expression<Func<Course, bool>> IsVisible = c => c.IsPublished && c.Category!.IsActive;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationHours { get; set; }
    public string? ImageUrl { get; set; }
    /// <summary>Average of the approved reviews (0 until there is one); kept up to date by the review service.</summary>
    public double Rating { get; set; }

    /// <summary>Number of approved reviews; kept up to date together with <see cref="Rating"/>.</summary>
    public int ReviewCount { get; set; }
    public int StudentCount { get; set; } = 0;
    public bool IsPopular { get; set; } = true;
    public bool IsPublished { get; set; } = true;
    public bool HasCertificate { get; set; } = true;
    public string Format { get; set; } = "Onlayn";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>A course can be taught by several instructors, and an instructor can teach several courses.</summary>
    public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<CourseReview> Reviews { get; set; } = new List<CourseReview>();
}
