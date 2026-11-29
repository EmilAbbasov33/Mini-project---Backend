namespace ElearningMvc.Services.Interfaces;

public interface IEnrollmentService
{
    Task<OperationResult> EnrollUserAsync(int courseId, string userId, CancellationToken ct = default);
    Task<OperationResult> SetStatusAsync(int id, EnrollmentStatus status, CancellationToken ct = default);
    Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default);
}
