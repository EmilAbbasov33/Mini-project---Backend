using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Enrollments.View)]
public class EnrollmentsController(AppDbContext context, IEnrollmentService enrollmentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        EnrollmentStatus? status = null,
        int? courseId = null,
        int page = 1,
        CancellationToken ct = default)
    {
        var statusCounts = await context.Enrollments
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        var allCount = statusCounts.Values.Sum();
        var activeCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Active);
        var completedCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Completed);
        var cancelledCount = statusCounts.GetValueOrDefault(EnrollmentStatus.Cancelled);

        var query = context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.AppUser)
            .AsNoTracking();

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        if (courseId is > 0)
            query = query.Where(e => e.CourseId == courseId.Value);

        var enrollments = await query
            .OrderByDescending(e => e.EnrolledAt)
            .ThenByDescending(e => e.Id)
            .ToPagedResultAsync(page, pageSize: 20, ct);

        var courses = await context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Title)
            .Select(c => new EnrollmentCourseFilterOptionVM(c.Id, c.Title))
            .ToListAsync(ct);

        var cutoff = DateTime.UtcNow.Date.AddDays(-29);
        var recentCount = await context.Enrollments.AsNoTracking().CountAsync(e => e.EnrolledAt >= cutoff, ct);

        var vm = new AdminEnrollmentListVM
        {
            Enrollments = enrollments,
            Courses = courses,
            Status = status,
            CourseId = courseId,
            AllCount = allCount,
            ActiveCount = activeCount,
            CompletedCount = completedCount,
            CancelledCount = cancelledCount
        };

        this.SetAside(new AsideCardVM(
            Image: "enrollments.webp",
            Title: "Bilet kəsmələri",
            Summary: $"Son 30 gündə {recentCount} yeni yazılma.",
            Stats:
            [
                new("Aktiv", activeCount.ToString()),
                new("Tamamlanıb", completedCount.ToString()),
                new("Ləğv edilib", cancelledCount.ToString())
            ],
            SceneName: "Enrollments",
            SceneData: new VitrinSceneDataVM
            {
                ActiveEnrollments = activeCount,
                CompletedEnrollments = completedCount,
                CancelledEnrollments = cancelledCount
            }));

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Enrollments.Edit)]
    public async Task<IActionResult> SetStatus(int id, EnrollmentStatus status, EnrollmentStatus? filter, int? courseId, int page = 1, CancellationToken ct = default)
    {
        var result = await enrollmentService.SetStatusAsync(id, status, ct);
        if (result.Succeeded)
            this.FlashSuccess("Qeydiyyatın statusu yeniləndi.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index), new { status = filter, courseId, page });
    }
}