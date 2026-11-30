using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Enrollments.View)]
public class EnrollmentsController(IEnrollmentService enrollmentService, ICourseService courseService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        EnrollmentStatus? status = null,
        int? courseId = null,
        int page = 1,
        CancellationToken ct = default)
    {
        var vm = await enrollmentService.GetAdminListAsync(status, courseId, page, ct);
        vm = vm with { Courses = await courseService.GetOptionsAsync(ct) };

        this.SetAside(new AsideCardVM(
            Image: "enrollments.webp",
            Title: "Bilet kəsmələri",
            Summary: $"Son 30 gündə {vm.RecentCount} yeni yazılma.",
            Stats:
            [
                new(EnrollmentStatus.Active.ToLabel(), vm.ActiveCount.ToString()),
                new(EnrollmentStatus.Completed.ToLabel(), vm.CompletedCount.ToString()),
                new(EnrollmentStatus.Cancelled.ToLabel(), vm.CancelledCount.ToString())
            ],
            SceneName: "Enrollments",
            SceneData: new VitrinSceneDataVM
            {
                ActiveEnrollments = vm.ActiveCount,
                CompletedEnrollments = vm.CompletedCount,
                CancelledEnrollments = vm.CancelledCount
            }));

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Enrollments.Edit)]
    public async Task<IActionResult> SetStatus(int id, EnrollmentStatus status, EnrollmentStatus? filter, int? courseId, int page = 1, CancellationToken ct = default)
    {
        this.Flash(await enrollmentService.SetStatusAsync(id, status, ct), "Qeydiyyatın statusu yeniləndi.");
        return RedirectToAction(nameof(Index), new { status = filter, courseId, page });
    }
}