using ElearningMvc.Models.Mapping;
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
        var items = (await featureService.GetAllAsync(ct)).ToList();
        var activeCount = items.Count(f => f.IsActive);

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
    public IActionResult Create()
    {
        return View(new FeatureCardVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(FeatureCardVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => featureService.CreateAsync(model, ct), "Üstünlük kartı uğurla əlavə edildi.");

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await featureService.GetByIdAsync(id, ct);
        return item is null ? NotFound() : View(item.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(FeatureCardVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => featureService.UpdateAsync(model, ct), "Üstünlük kartı uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => featureService.DeleteAsync(id, ct), "Üstünlük kartı uğurla silindi.");
}
