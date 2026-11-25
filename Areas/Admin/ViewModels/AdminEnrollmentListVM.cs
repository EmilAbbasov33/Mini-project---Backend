using ElearningMvc.Models.Entities;

namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed record EnrollmentCourseFilterOption(int Id, string Title);

public sealed class AdminEnrollmentListVM
{
    public PagedResult<Enrollment> Enrollments { get; init; } = null!;
    public IReadOnlyList<EnrollmentCourseFilterOption> Courses { get; init; } = [];
    public EnrollmentStatus? Status { get; init; }
    public int? CourseId { get; init; }
    public int AllCount { get; init; }
    public int ActiveCount { get; init; }
    public int CompletedCount { get; init; }
    public int CancelledCount { get; init; }
}
