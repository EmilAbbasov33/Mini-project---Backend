namespace ElearningMvc.Services.Interfaces;

public interface IEnrollmentService
{
    Task<OperationResult> EnrollUserAsync(int courseId, string userId, CancellationToken ct = default);
    Task<OperationResult> SetStatusAsync(int id, EnrollmentStatus status, CancellationToken ct = default);
    Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>The admin enrollment table: filters, one page and the counters per status (the course filter is added by the caller).</summary>
    Task<AdminEnrollmentListVM> GetAdminListAsync(EnrollmentStatus? status, int? courseId, int page, CancellationToken ct = default);
}
