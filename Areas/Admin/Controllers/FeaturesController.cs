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
public class FeaturesController(IFeatureCardService featureService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await featureService.GetAllAsync(ct);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new FeatureCardInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FeatureCardInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await featureService.CreateAsync(model, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        this.FlashSuccess("Üstünlük kartı uğurla əlavə edildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await featureService.GetByIdAsync(id, ct);
        if (item == null)
        {
            return NotFound();
        }

        return View(item.ToInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FeatureCardInputModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await featureService.UpdateAsync(model, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        this.FlashSuccess("Üstünlük kartı uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await featureService.DeleteAsync(id, ct);
        if (!result.Succeeded)
        {
            this.FlashError(result.Error!);
        }
        else
        {
            this.FlashSuccess("Üstünlük kartı uğurla silindi.");
        }

        return RedirectToAction(nameof(Index));
    }
}
