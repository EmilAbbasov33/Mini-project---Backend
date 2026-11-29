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
        if (!await TryActivateEnrollmentAsync(courseId, userId, ct))
        {
            return OperationResult.Failure(AlreadyEnrolledMessage);
        }

        await AddToStudentCountAsync(courseId, 1, ct);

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

        return OperationResult.Success();
    }

    /// <summary>Creates the enrollment, or re-activates a cancelled one (the unique index allows one row per user and course).</summary>
    private async Task<bool> TryActivateEnrollmentAsync(int courseId, string userId, CancellationToken ct)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.AppUserId == userId, ct);

        if (enrollment is { Status: not EnrollmentStatus.Cancelled })
        {
            return false;
        }

        if (enrollment == null)
        {
            context.Enrollments.Add(new Enrollment { CourseId = courseId, AppUserId = userId });
        }
        else
        {
            enrollment.Status = EnrollmentStatus.Active;
            enrollment.EnrolledAt = DateTime.UtcNow;
        }

        try
        {
            await context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Drop the failed write so it is not retried by a later SaveChanges in this request.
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
    public async Task<OperationResult> SetStatusAsync(int id, EnrollmentStatus status, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(status))
            return OperationResult.Failure("Yanlış status seçilib.");

        var enrollment = await context.Enrollments.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (enrollment == null)
            return OperationResult.NotFound("Qeydiyyat tapılmadı.");

        // StudentCount holds everyone who is not cancelled, so only crossing that line changes it.
        var wasCounted = enrollment.Status != EnrollmentStatus.Cancelled;
        var isCounted = status != EnrollmentStatus.Cancelled;
        if (enrollment.Status == status)
            return OperationResult.Success();

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        enrollment.Status = status;
        await context.SaveChangesAsync(ct);

        if (wasCounted != isCounted)
        {
            await AddToStudentCountAsync(enrollment.CourseId, isCounted ? 1 : -1, ct);
        }

        await transaction.CommitAsync(ct);
        return OperationResult.Success();
    }

    /// <summary>Atomic change in SQL, so concurrent enrollments never lose an update.</summary>
    private Task<int> AddToStudentCountAsync(int courseId, int delta, CancellationToken ct) =>
        context.Courses
            .Where(c => c.Id == courseId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.StudentCount, c => c.StudentCount + delta), ct);
    public Task<bool> IsUserEnrolledAsync(int courseId, string userId, CancellationToken ct = default) =>
        context.Enrollments.Where(Enrollment.IsNotCancelled).AnyAsync(e => e.CourseId == courseId && e.AppUserId == userId, ct);
}
