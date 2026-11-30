using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class EnrollmentService(AppDbContext context) : IEnrollmentService
{
    private const string AlreadyEnrolledMessage = "Siz artıq bu kursa yazılmısınız.";

    public async Task<OperationResult> EnrollUserAsync(int courseId, int? instructorId, string userId, CancellationToken ct = default)
    {
        var validation = await ValidateEnrollmentAsync(courseId, ct);
        if (!validation.Succeeded) return validation;

        // One instructor is chosen automatically; with several the student must pick one of them.
        var instructorIds = await context.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.Instructors.Select(i => i.Id))
            .ToListAsync(ct);

        if (instructorIds.Count <= 1)
            instructorId = instructorIds.Count == 1 ? instructorIds[0] : null;
        else if (instructorId is not int id || !instructorIds.Contains(id))
            return OperationResult.Failure("Təlimçi seçin.");

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        if (!await TryActivateEnrollmentAsync(courseId, userId, instructorId, ct))
        {
            return OperationResult.Failure(AlreadyEnrolledMessage);
        }

        await AddToStudentCountAsync(courseId, 1, ct);

        await transaction.CommitAsync(ct);
        return OperationResult.Success();
    }

    private async Task<OperationResult> ValidateEnrollmentAsync(int courseId, CancellationToken ct)
    {
        var course = context.Courses.Where(c => c.Id == courseId);

        if (!await course.AnyAsync(ct))
            return OperationResult.NotFound("Kurs tapılmadı.");

        if (!await course.AnyAsync(Course.IsVisible, ct))
            return OperationResult.Failure("Bu kurs hazırda qeydiyyat üçün açıq deyil.");

        return OperationResult.Success();
    }

    /// <summary>Creates the enrollment, or re-activates a cancelled one (the unique index allows one row per user and course).</summary>
    private async Task<bool> TryActivateEnrollmentAsync(int courseId, string userId, int? instructorId, CancellationToken ct)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.AppUserId == userId, ct);

        if (enrollment is { Status: not EnrollmentStatus.Cancelled })
        {
            return false;
        }

        if (enrollment == null)
        {
            context.Enrollments.Add(new Enrollment { CourseId = courseId, AppUserId = userId, InstructorId = instructorId });
        }
        else
        {
            enrollment.Status = EnrollmentStatus.Active;
            enrollment.EnrolledAt = DateTime.UtcNow;
            enrollment.InstructorId = instructorId;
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

    public Task<string?> GetInstructorNameAsync(int courseId, string userId, CancellationToken ct = default) =>
        context.Enrollments
            .Where(Enrollment.IsNotCancelled)
            .Where(e => e.CourseId == courseId && e.AppUserId == userId)
            .Select(e => e.Instructor != null ? e.Instructor.FullName : null)
            .FirstOrDefaultAsync(ct);

    public async Task<AdminEnrollmentListVM> GetAdminListAsync(
        EnrollmentStatus? status, int? courseId, int page, CancellationToken ct = default)
    {
        // The tab counters always describe every enrollment, whatever filter is selected.
        var statusCounts = await context.Enrollments
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

        var query = context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.AppUser)
            .Include(e => e.Instructor)
            .AsNoTracking();

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        if (courseId is > 0)
            query = query.Where(e => e.CourseId == courseId.Value);

        var cutoff = DateTime.UtcNow.Date.AddDays(-29);

        return new AdminEnrollmentListVM
        {
            Enrollments = await query
                .OrderByDescending(e => e.EnrolledAt)
                .ThenByDescending(e => e.Id)
                .ToPagedResultAsync(page, pageSize: 20, ct),
            Status = status,
            CourseId = courseId,
            AllCount = statusCounts.Values.Sum(),
            ActiveCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Active),
            CompletedCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Completed),
            CancelledCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Cancelled),
            RecentCount = await context.Enrollments.CountAsync(e => e.EnrolledAt >= cutoff, ct)
        };
    }
}
