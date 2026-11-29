using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Courses;

/// <summary>A record, so the controller can add the category filter with a <c>with</c> expression.</summary>
public sealed record AdminCourseListVM
{
    public PagedResult<Course> Courses { get; init; } = null!;
    public IReadOnlyList<CategoryListItemVM> Categories { get; init; } = [];
    public string Visibility { get; init; } = "all";
    public string? Search { get; init; }
    public int? CategoryId { get; init; }
    public int AllCount { get; init; }
    public int PublishedCount { get; init; }
    public int HiddenCount { get; init; }
    public int MaxStudents { get; init; }

    /// <summary>The course with the most students, for the aside card; null when there are no courses.</summary>
    public (string Title, int StudentCount)? TopCourse { get; init; }
}
