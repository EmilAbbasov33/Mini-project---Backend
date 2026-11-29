using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Reviews.View)]
public class ReviewsController(IReviewService reviewService, AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? status = null, int? courseId = null, int page = 1, CancellationToken ct = default)
    {
        bool? approved = status switch
        {
            "pending" => false,
            "approved" => true,
            _ => null
        };

        var (all, pending, approvedCount) = await reviewService.GetCountsAsync(ct);

        var courses = await context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Title)
            .Select(c => new AdminReviewCourseOptionVM(c.Id, c.Title))
            .ToListAsync(ct);

        var vm = new AdminReviewListVM
        {
            Reviews = await reviewService.GetPageAsync(approved, courseId, page, 20, ct),
            Courses = courses,
            Approved = approved,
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
    public Task<IActionResult> Approve(int id, string? status, int? courseId, CancellationToken ct) =>
        SetApprovedAsync(id, true, "Rəy təsdiqləndi.", status, courseId, ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Reviews.Approve)]
    public Task<IActionResult> Reject(int id, string? status, int? courseId, CancellationToken ct) =>
        SetApprovedAsync(id, false, "Rəy yayımdan götürüldü.", status, courseId, ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Reviews.Delete)]
    public async Task<IActionResult> Delete(int id, string? status, int? courseId, CancellationToken ct)
    {
        var result = await reviewService.DeleteAsync(id, ct);
        if (result.Succeeded)
            this.FlashSuccess("Rəy silindi.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index), new { status, courseId });
    }

    private async Task<IActionResult> SetApprovedAsync(int id, bool approved, string successMessage, string? status, int? courseId, CancellationToken ct)
    {
        var result = await reviewService.SetApprovedAsync(id, approved, ct);
        if (result.Succeeded)
            this.FlashSuccess(successMessage);
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index), new { status, courseId });
    }
}
