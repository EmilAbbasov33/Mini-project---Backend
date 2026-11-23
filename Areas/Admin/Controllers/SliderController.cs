using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Security;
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
        return View(new SliderItemInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SliderItemInputModel model, CancellationToken ct)
    {
        if (model.ImageFile == null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), "Slayd şəkli mütləq seçilməlidir.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await sliderService.CreateAsync(model, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        this.FlashSuccess("Slayd uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await sliderService.GetByIdAsync(id, ct);
        if (item == null)
        {
            return NotFound();
        }

        return View(item.ToInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SliderItemInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await sliderService.UpdateAsync(model, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        this.FlashSuccess("Slayd uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await sliderService.DeleteAsync(id, ct);
        if (!result.Succeeded)
        {
            this.FlashError(result.Error!);
        }
        else
        {
            this.FlashSuccess("Slayd uğurla silindi.");
        }

        return RedirectToAction(nameof(Index));
    }
}
