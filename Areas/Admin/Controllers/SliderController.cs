using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Content.Manage)]
public class SliderController(ISliderService sliderService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await sliderService.GetAllAsync(ct);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SliderItemVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(SliderItemVM model, CancellationToken ct)
    {
        if (model.ImageFile == null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), "Slayd şəkli mütləq seçilməlidir.");
        }

        return this.SaveAsync(model, () => sliderService.CreateAsync(model, ct), "Slayd uğurla əlavə edildi.");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await sliderService.GetByIdAsync(id, ct);
        if (item == null)
        {
            return NotFound();
        }

        return View(item.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(SliderItemVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => sliderService.UpdateAsync(model, ct), "Slayd uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => sliderService.DeleteAsync(id, ct), "Slayd uğurla silindi.");
}
