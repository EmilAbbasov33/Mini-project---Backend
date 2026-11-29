using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class ReviewService(AppDbContext context) : IReviewService
{
    /// <summary>The course page shows at most this many reviews.</summary>
    private const int MaxPublicReviews = 50;

    /// <summary>Approved reviews of a course, newest first.</summary>
    private async Task<IReadOnlyList<ReviewItemVM>> GetApprovedAsync(int courseId, CancellationToken ct) =>
        await context.CourseReviews
            .AsNoTracking()
            .Where(r => r.CourseId == courseId && r.IsApproved)
            .OrderByDescending(r => r.SubmittedAt)
            .ThenByDescending(r => r.Id)
            .Take(MaxPublicReviews)
            .Select(r => new ReviewItemVM(r.Id, r.AppUser!.FullName, r.AppUser.ProfilePictureUrl, r.Rating, r.Comment, r.SubmittedAt, r.AppUser.Occupation, r.AppUser.JobTitle))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ReviewSourceVM>> GetApprovedSourcesAsync(CancellationToken ct = default) =>
        await context.CourseReviews
            .AsNoTracking()
            .Where(r => r.IsApproved)
            .OrderByDescending(r => r.SubmittedAt)
            .ThenByDescending(r => r.Id)
            .Select(r => new ReviewSourceVM(r.Id, r.AppUser!.FullName, r.AppUser.ProfilePictureUrl, r.Course!.Title, r.Rating, r.Comment, r.AppUser.Occupation, r.AppUser.JobTitle))
            .ToListAsync(ct);

    public async Task<CourseReviewsVM> GetCourseReviewsAsync(int courseId, string? userId, bool canReview, CancellationToken ct = default)
    {
        var reviews = new CourseReviewsVM
        {
            Items = await GetApprovedAsync(courseId, ct),
            Form = new ReviewVM { CourseId = courseId },
            CanReview = canReview
        };

        if (string.IsNullOrEmpty(userId)) return reviews;

        // One query for the user's own review: it pre-fills the form, and while it is pending only they see it.
        var own = await context.CourseReviews
            .Where(r => r.CourseId == courseId && r.AppUserId == userId)
            .Select(r => new
            {
                r.Rating,
                r.Comment,
                r.IsApproved,
                Item = new ReviewItemVM(r.Id, r.AppUser!.FullName, r.AppUser.ProfilePictureUrl, r.Rating, r.Comment, r.SubmittedAt, r.AppUser.Occupation, r.AppUser.JobTitle)
            })
            .FirstOrDefaultAsync(ct);

        if (own != null)
        {
            reviews.HasOwnReview = true;
            reviews.PendingOwn = own.IsApproved ? null : own.Item;
            reviews.Form.Rating = own.Rating;
            reviews.Form.Comment = own.Comment;
        }

        return reviews;
    }

    /// <summary>Only students with a running or finished enrollment (not a cancelled one) may review a course.</summary>
    private Task<bool> CanReviewAsync(int courseId, string userId, CancellationToken ct) =>
        context.Enrollments.Where(Enrollment.IsNotCancelled).AnyAsync(e => e.CourseId == courseId && e.AppUserId == userId, ct);

    public async Task<OperationResult> SubmitAsync(string userId, ReviewVM model, CancellationToken ct = default)
    {
        // Same visibility rule as the public course page.
        var courseVisible = await context.Courses.AnyAsync(c => c.Id == model.CourseId && c.IsPublished && c.Category!.IsActive, ct);
        if (!courseVisible)
        {
            return OperationResult.NotFound("Kurs tapılmadı.");
        }

        if (!await CanReviewAsync(model.CourseId, userId, ct))
        {
            return OperationResult.Failure("Rəy yazmaq üçün əvvəlcə bu kursa yazılmalısınız.");
        }

        var review = await context.CourseReviews.FirstOrDefaultAsync(r => r.CourseId == model.CourseId && r.AppUserId == userId, ct);
        if (review == null)
        {
            review = new CourseReview { CourseId = model.CourseId, AppUserId = userId };
            context.CourseReviews.Add(review);
        }

        review.Rating = model.Rating;
        review.Comment = model.Comment.Trim();
        review.IsApproved = false;
        review.SubmittedAt = DateTime.UtcNow;

        try
        {
            await SaveAndRecalculateAsync(model.CourseId, ct);
        }
        catch (DbUpdateException)
        {
            // The unique (course, user) index caught a double submit.
            return OperationResult.Failure("Rəyiniz artıq göndərilib. Səhifəni yeniləyib yenidən cəhd edin.");
        }

        return OperationResult.Success();
    }

    public Task<PagedResult<CourseReview>> GetPageAsync(bool? approved, int? courseId, int page, int pageSize = 20, CancellationToken ct = default)
    {
        var query = context.CourseReviews
            .Include(r => r.AppUser)
            .Include(r => r.Course)
            .AsNoTracking();

        if (approved.HasValue)
            query = query.Where(r => r.IsApproved == approved.Value);

        if (courseId is > 0)
            query = query.Where(r => r.CourseId == courseId.Value);

        return query
            .OrderByDescending(r => r.SubmittedAt)
            .ThenByDescending(r => r.Id)
            .ToPagedResultAsync(page, pageSize, ct);
    }

    public async Task<(int All, int Pending, int Approved)> GetCountsAsync(CancellationToken ct = default)
    {
        var counts = await context.CourseReviews
            .GroupBy(r => r.IsApproved)
            .Select(g => new { Approved = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var approved = counts.FirstOrDefault(x => x.Approved)?.Count ?? 0;
        var pending = counts.FirstOrDefault(x => !x.Approved)?.Count ?? 0;
        return (approved + pending, pending, approved);
    }

    public async Task<OperationResult> SetApprovedAsync(int id, bool approved, CancellationToken ct = default)
    {
        var review = await context.CourseReviews.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (review == null)
        {
            return OperationResult.NotFound("Rəy tapılmadı.");
        }

        if (review.IsApproved != approved)
        {
            review.IsApproved = approved;
            await SaveAndRecalculateAsync(review.CourseId, ct);
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var review = await context.CourseReviews.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (review == null)
        {
            return OperationResult.NotFound("Rəy tapılmadı.");
        }

        context.CourseReviews.Remove(review);
        await SaveAndRecalculateAsync(review.CourseId, ct);
        return OperationResult.Success();
    }

    /// <summary>Saves the pending review change and refreshes the course rating in one transaction, so they never disagree.</summary>
    private async Task SaveAndRecalculateAsync(int courseId, CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        await context.SaveChangesAsync(ct);
        await ReviewAggregates.RecalculateAsync(context, courseId, ct);
        await transaction.CommitAsync(ct);
    }
}
