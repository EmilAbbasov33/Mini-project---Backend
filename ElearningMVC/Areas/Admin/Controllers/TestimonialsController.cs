using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Testimonials.View)]
public class TestimonialsController(ITestimonialService testimonialService, IReviewService reviewService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = (await testimonialService.GetAllTestimonialsAsync(activeOnly: false, ct)).ToList();
        var activeCount = items.Count(t => t.IsActive);

        this.SetAside(new AsideCardVM(
            Image: "testimonials.webp",
            Title: "Rəylər lövhəsi",
            Summary: $"Ana səhifədə {activeCount} rəy növbə ilə göstərilir.",
            Stats: [new("Rəy", items.Count.ToString())],
            SceneName: "Testimonials",
            SceneData: new VitrinSceneDataVM
            {
                TotalTestimonials = items.Count
            }));

        return View(items);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Testimonials.Create)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadReviewSourcesAsync(ct);
        return View(new TestimonialVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Testimonials.Create)]
    public async Task<IActionResult> Create(TestimonialVM model, CancellationToken ct)
    {
        await LoadReviewSourcesAsync(ct);
        return await this.SaveAsync(model, () => testimonialService.CreateTestimonialAsync(model, ct), "Rəy uğurla əlavə edildi.");
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Testimonials.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await testimonialService.GetTestimonialByIdAsync(id, ct);
        return entity is null ? NotFound() : View(entity.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Testimonials.Edit)]
    public Task<IActionResult> Edit(TestimonialVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => testimonialService.UpdateTestimonialAsync(model, ct), "Rəy uğurla yeniləndi.");

    private async Task LoadReviewSourcesAsync(CancellationToken ct) =>
        ViewData["ReviewSources"] = await reviewService.GetApprovedSourcesAsync(ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Testimonials.Delete)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => testimonialService.DeleteTestimonialAsync(id, ct), "Rəy uğurla silindi.");
}
