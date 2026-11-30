using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Courses;

public class CourseDetailVM
{
    public Course Course { get; set; } = null!;
    public bool IsUserEnrolled { get; set; }

    /// <summary>The instructor the signed-in student chose; null when not enrolled or none was chosen.</summary>
    public string? MyInstructorName { get; set; }
    public CourseReviewsVM Reviews { get; set; } = new();
    public IEnumerable<Course> RelatedCourses { get; set; } = new List<Course>();
}
