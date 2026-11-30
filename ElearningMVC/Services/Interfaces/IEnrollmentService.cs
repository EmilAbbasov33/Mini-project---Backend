namespace ElearningMvc.Services.Interfaces;

public interface IEnrollmentService
{
    /// <summary>With several instructors <paramref name="instructorId"/> must be one of them; with one it is chosen automatically.</summary>
    Task<OperationResult> EnrollUserAsync(int courseId, int? instructorId, string userId, CancellationToken ct = default);
    Task<OperationResult> SetStatusAsync(int id, EnrollmentStatus status, CancellationToken ct = default);
    Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>The name of the instructor the user chose for this course; null when not enrolled or none was chosen.</summary>
    Task<string?> GetInstructorNameAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>The admin enrollment table: filters, one page and the counters per status (the course filter is added by the caller).</summary>
    Task<AdminEnrollmentListVM> GetAdminListAsync(EnrollmentStatus? status, int? courseId, int page, CancellationToken ct = default);
}
