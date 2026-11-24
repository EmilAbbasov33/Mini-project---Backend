using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Courses;

public class CourseListVM
{
    public PagedResult<Course> Courses { get; set; } = new([], 1, 1, 0);
    public IEnumerable<CategoryListItemVM> Categories { get; set; } = [];
    public int? SelectedCategoryId { get; set; }
    public string? SearchTerm { get; set; }
}
