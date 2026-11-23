using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Testimonials.Manage)]
public class TestimonialsController(ITestimonialService testimonialService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await testimonialService.GetAllTestimonialsAsync(activeOnly: false, ct));
    }

    [HttpGet]
    public IActionResult Create() => View(new TestimonialInputModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TestimonialInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await testimonialService.CreateTestimonialAsync(model, ct);
        this.FlashSuccess("Rəy uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = await testimonialService.GetTestimonialByIdAsync(id, ct);
        return entity == null ? NotFound() : View(entity.ToInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TestimonialInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await testimonialService.UpdateTestimonialAsync(model, ct);
        if (result.IsNotFound)
        {
            return NotFound();
        }

        this.FlashSuccess("Rəy uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await testimonialService.DeleteTestimonialAsync(id, ct);
        if (result.Succeeded)
        {
            this.FlashSuccess("Rəy uğurla silindi.");
        }
        else
        {
            this.FlashError(result.Error!);
        }

        return RedirectToAction(nameof(Index));
    }
}
