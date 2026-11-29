using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Reviews;

public sealed record AdminReviewCourseOptionVM(int Id, string Title);

public class AdminReviewListVM
{
    public PagedResult<CourseReview> Reviews { get; set; } = null!;
    public IReadOnlyList<AdminReviewCourseOptionVM> Courses { get; set; } = [];

    /// <summary>null = all, true = approved, false = waiting for approval.</summary>
    public bool? Approved { get; set; }
    public int? CourseId { get; set; }

    public int AllCount { get; set; }
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
}
