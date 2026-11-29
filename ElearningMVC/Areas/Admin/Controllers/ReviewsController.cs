using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Reviews.View)]
public class ReviewsController(IReviewService reviewService, ICourseService courseService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(ReviewFilter status = ReviewFilter.All, int? courseId = null, int page = 1, CancellationToken ct = default)
    {
        var (all, pending, approvedCount) = await reviewService.GetCountsAsync(ct);

        var vm = new AdminReviewListVM
        {
            Reviews = await reviewService.GetPageAsync(status, courseId, page, 20, ct),
            Courses = await courseService.GetOptionsAsync(ct),
            Status = status,
            CourseId = courseId,
            AllCount = all,
            PendingCount = pending,
            ApprovedCount = approvedCount
        };

        this.SetAside(new AsideCardVM(
            Image: "testimonials.webp",
            Title: "Kurs rəyləri",
            Summary: pending > 0
                ? $"{pending} rəy təsdiq gözləyir."
                : "Bütün rəylər yoxlanıb.",
            Stats:
            [
                new("Cəmi", all.ToString()),
                new("Gözləyir", pending.ToString()),
                new("Təsdiqlənib", approvedCount.ToString())
            ],
            SceneName: "Testimonials",
            SceneData: new VitrinSceneDataVM
            {
                TotalTestimonials = all
            }));

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Reviews.Approve)]
    public Task<IActionResult> Approve(int id, ReviewFilter status = ReviewFilter.All, int? courseId = null, CancellationToken ct = default) =>
        SetApprovedAsync(id, true, "Rəy təsdiqləndi.", status, courseId, ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Reviews.Approve)]
    public Task<IActionResult> Reject(int id, ReviewFilter status = ReviewFilter.All, int? courseId = null, CancellationToken ct = default) =>
        SetApprovedAsync(id, false, "Rəy yayımdan götürüldü.", status, courseId, ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Reviews.Delete)]
    public async Task<IActionResult> Delete(int id, ReviewFilter status = ReviewFilter.All, int? courseId = null, CancellationToken ct = default)
    {
        this.Flash(await reviewService.DeleteAsync(id, ct), "Rəy silindi.");
        return RedirectToAction(nameof(Index), new { status = ToQuery(status), courseId });
    }

    private async Task<IActionResult> SetApprovedAsync(int id, bool approved, string successMessage, ReviewFilter status, int? courseId, CancellationToken ct)
    {
        this.Flash(await reviewService.SetApprovedAsync(id, approved, ct), successMessage);
        return RedirectToAction(nameof(Index), new { status = ToQuery(status), courseId });
    }

    private static string? ToQuery(ReviewFilter status) =>
        status == ReviewFilter.All ? null : status.ToString().ToLowerInvariant();
}
