using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IEnrollmentService
{
    Task<OperationResult> EnrollUserAsync(int courseId, string userId, CancellationToken ct = default);
    Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default);
    Task<PagedResult<Enrollment>> GetEnrollmentsPageAsync(int page = 1, CancellationToken ct = default);
    Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(string userId, CancellationToken ct = default);
}
