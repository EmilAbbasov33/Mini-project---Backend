using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IReviewService
{
    /// <summary>Every approved review, newest first (the testimonial form picks from these).</summary>
    Task<IReadOnlyList<ReviewSourceVM>> GetApprovedSourcesAsync(CancellationToken ct = default);

    /// <summary>
    /// The reviews section of a course page: approved reviews and, for a signed-in user, the form pre-filled
    /// with their own review (shown to them while it waits for approval). <paramref name="canReview"/> is
    /// whether the user is enrolled; only enrolled students may write a review.
    /// </summary>
    Task<CourseReviewsVM> GetCourseReviewsAsync(int courseId, string? userId, bool canReview, CancellationToken ct = default);

    /// <summary>Creates the user's review or edits it; either way it waits for approval again.</summary>
    Task<OperationResult> SubmitAsync(string userId, ReviewVM model, CancellationToken ct = default);

    Task<PagedResult<CourseReview>> GetPageAsync(ReviewFilter status, int? courseId, int page, int pageSize = 20, CancellationToken ct = default);

    Task<(int All, int Pending, int Approved)> GetCountsAsync(CancellationToken ct = default);

    Task<OperationResult> SetApprovedAsync(int id, bool approved, CancellationToken ct = default);

    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
