using ElearningMvc.Models.Entities;

namespace ElearningMvc.ViewModels.Enrollments;

public sealed class AdminEnrollmentListVM
{
    public PagedResult<Enrollment> Enrollments { get; init; } = null!;
    public IReadOnlyList<EnrollmentCourseFilterOptionVM> Courses { get; init; } = [];
    public EnrollmentStatus? Status { get; init; }
    public int? CourseId { get; init; }
    public int AllCount { get; init; }
    public int ActiveCount { get; init; }
    public int CompletedCount { get; init; }
    public int CancelledCount { get; init; }

    /// <summary>Enrollments of the last 30 days, for the aside card.</summary>
    public int RecentCount { get; init; }
}
