using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class EnrollmentService(AppDbContext context) : IEnrollmentService
{
    private const string AlreadyEnrolledMessage = "Siz artıq bu kursa yazılmısınız.";

    public async Task<OperationResult> EnrollUserAsync(int courseId, string userId, CancellationToken ct = default)
    {
        var validation = await ValidateEnrollmentAsync(courseId, userId, ct);
        if (!validation.Succeeded) return validation;

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        if (!await TryInsertEnrollmentAsync(courseId, userId, ct))
        {
            return OperationResult.Failure(AlreadyEnrolledMessage);
        }

        // Atomic increment in SQL, so concurrent enrollments never lose an update.
        await context.Courses
            .Where(c => c.Id == courseId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.StudentCount, c => c.StudentCount + 1), ct);

        await transaction.CommitAsync(ct);
        return OperationResult.Success();
    }

    private async Task<OperationResult> ValidateEnrollmentAsync(int courseId, string userId, CancellationToken ct)
    {
        var course = await context.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId, ct);

        if (course == null)
            return OperationResult.NotFound("Kurs tapılmadı.");

        if (!course.IsPublished || (course.Category != null && !course.Category.IsActive))
            return OperationResult.Failure("Bu kurs hazırda qeydiyyat üçün açıq deyil.");

        if (await IsUserEnrolledAsync(courseId, userId, ct))
            return OperationResult.Failure(AlreadyEnrolledMessage);

        return OperationResult.Success();
    }

    private async Task<bool> TryInsertEnrollmentAsync(int courseId, string userId, CancellationToken ct)
    {
        try
        {
            context.Enrollments.Add(new Enrollment { CourseId = courseId, AppUserId = userId });
            await context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Drop the failed insert so it is not retried by a later SaveChanges in this request.
            context.ChangeTracker.Clear();

            // The unique (CourseId, AppUserId) index caught a concurrent duplicate request.
            // Anything else (e.g. the course was deleted meanwhile) is a real error.
            if (await IsUserEnrolledAsync(courseId, userId, ct))
            {
                return false;
            }

            throw;
        }
    }

    public async Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default)
    {
        return await context.Enrollments
            .AnyAsync(e => e.CourseId == courseId && e.AppUserId == userId, ct);
    }

    public async Task<PagedResult<Enrollment>> GetEnrollmentsPageAsync(int page = 1, CancellationToken ct = default)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.AppUser)
            .AsNoTracking()
            .OrderByDescending(e => e.EnrolledAt)
            .ThenByDescending(e => e.Id)
            .ToPagedResultAsync(page, pageSize: 20, ct);
    }

    public async Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(string userId, CancellationToken ct = default)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .AsNoTracking()
            .Where(e => e.AppUserId == userId)
            .OrderByDescending(e => e.EnrolledAt)
            .ToListAsync(ct);
    }
}
