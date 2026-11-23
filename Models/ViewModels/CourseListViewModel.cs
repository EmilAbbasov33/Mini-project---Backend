using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Models.ViewModels;

public class CourseListViewModel
{
    public PagedResult<Course> Courses { get; set; } = new([], 1, 1, 0);
    public IEnumerable<CategorySummary> Categories { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
    public string? SearchTerm { get; set; }
}

public class CourseDetailViewModel
{
    public Course Course { get; set; } = null!;
    public bool IsUserEnrolled { get; set; }
    public IEnumerable<Course> RelatedCourses { get; set; } = new List<Course>();
}
