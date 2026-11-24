using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels;

public class CourseDetailVM
{
    public Course Course { get; set; } = null!;
    public bool IsUserEnrolled { get; set; }
    public IEnumerable<Course> RelatedCourses { get; set; } = new List<Course>();
}
