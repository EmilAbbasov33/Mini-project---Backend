using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IReviewService
{
    /// <summary>Approved reviews of a course, newest first.</summary>
    Task<IReadOnlyList<ReviewItemVM>> GetApprovedAsync(int courseId, CancellationToken ct = default);

    /// <summary>Every approved review, newest first (the testimonial form picks from these).</summary>
    Task<IReadOnlyList<ReviewSourceVM>> GetApprovedSourcesAsync(CancellationToken ct = default);

    /// <summary>The user's own review of a course while it is still pending, shaped like a public review.</summary>
    Task<ReviewItemVM?> GetPendingOwnAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>The user's own review of a course, approved or not.</summary>
    Task<CourseReview?> GetByUserAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>Only students with a running or finished enrollment (not a cancelled one) may review a course.</summary>
    Task<bool> CanReviewAsync(int courseId, string userId, CancellationToken ct = default);

    /// <summary>Creates the user's review or edits it; either way it waits for approval again.</summary>
    Task<OperationResult> SubmitAsync(string userId, ReviewVM model, CancellationToken ct = default);

    Task<PagedResult<CourseReview>> GetPageAsync(bool? approved, int? courseId, int page, int pageSize = 20, CancellationToken ct = default);

    Task<(int All, int Pending, int Approved)> GetCountsAsync(CancellationToken ct = default);

    Task<OperationResult> SetApprovedAsync(int id, bool approved, CancellationToken ct = default);

    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
