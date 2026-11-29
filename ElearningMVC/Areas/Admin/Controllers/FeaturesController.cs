using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Content.Manage)]
public class FeaturesController(IFeatureCardService featureService, IFeatureIconService iconService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = (await featureService.GetAllAsync(ct)).ToList();
        var activeCount = items.Count(f => f.IsActive);
        await LoadIconsAsync(ct);

        this.SetAside(new AsideCardVM(
            Image: "features.webp",
            Title: "Üstünlük kartları",
            Summary: $"{activeCount} kart ana səhifədə slayderin altında görünür.",
            Stats:
            [
                new("Aktiv", activeCount.ToString()),
                new("Cəmi", items.Count.ToString())
            ],
            SceneName: "Features",
            SceneData: new VitrinSceneDataVM
            {
                ActiveFeatures = activeCount
            }));

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadIconsAsync(ct);
        return View(new FeatureCardVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FeatureCardVM model, CancellationToken ct)
    {
        await LoadIconsAsync(ct);
        return await this.SaveAsync(model, () => featureService.CreateAsync(model, ct), "Üstünlük kartı uğurla əlavə edildi.");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await featureService.GetByIdAsync(id, ct);
        if (item is null)
        {
            return NotFound();
        }

        await LoadIconsAsync(ct);
        return View(item.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FeatureCardVM model, CancellationToken ct)
    {
        await LoadIconsAsync(ct);
        return await this.SaveAsync(model, () => featureService.UpdateAsync(model, ct), "Üstünlük kartı uğurla yeniləndi.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => featureService.DeleteAsync(id, ct), "Üstünlük kartı uğurla silindi.");

    // ---- icon library

    [HttpGet]
    public async Task<IActionResult> Icons(CancellationToken ct) => View(await iconService.GetItemsAsync(ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadIcon(FeatureIconVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.FlashError(string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            return RedirectToAction(nameof(Icons));
        }

        var result = await iconService.CreateAsync(model, ct);
        if (result.Succeeded)
            this.FlashSuccess("İkon kitabxanaya əlavə edildi.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Icons));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DeleteIcon(int id, CancellationToken ct) =>
        this.DeleteAsync(() => iconService.DeleteAsync(id, ct), "İkon silindi.", nameof(Icons));

    private async Task LoadIconsAsync(CancellationToken ct) =>
        ViewData["FeatureIcons"] = await iconService.GetAllAsync(ct);
}