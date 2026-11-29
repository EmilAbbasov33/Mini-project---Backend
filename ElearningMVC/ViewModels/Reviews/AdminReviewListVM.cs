using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Reviews;

public class AdminReviewListVM
{
    public PagedResult<CourseReview> Reviews { get; set; } = null!;
    public IReadOnlyList<CourseOptionVM> Courses { get; set; } = [];

    public ReviewFilter Status { get; set; } = ReviewFilter.All;
    public int? CourseId { get; set; }

    public int AllCount { get; set; }
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
}
