using ElearningMvc.Data;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services;

/// <summary>Keeps <c>Course.Rating</c> and <c>Course.ReviewCount</c> equal to the approved reviews.</summary>
public static class ReviewAggregates
{
    public static async Task RecalculateAsync(AppDbContext context, int courseId, CancellationToken ct = default)
    {
        var stats = await context.CourseReviews
            .Where(r => r.CourseId == courseId && r.IsApproved)
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Average = g.Average(r => (double)r.Rating) })
            .FirstOrDefaultAsync(ct);

        var count = stats?.Count ?? 0;
        var average = stats == null ? 0d : Math.Round(stats.Average, 1);

        await context.Courses
            .Where(c => c.Id == courseId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Rating, average)
                .SetProperty(c => c.ReviewCount, count), ct);
    }
}
