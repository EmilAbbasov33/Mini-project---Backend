using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Content.View)]
public class SliderController(ISliderService sliderService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = (await sliderService.GetAllAsync(ct)).ToList();
        var activeCount = items.Count(s => s.IsActive);
        var inactiveCount = items.Count - activeCount;

        this.SetAside(new AsideCardVM(
            Image: "slider.webp",
            Title: "Telefonda görünüş",
            Summary: $"Ana səhifədə {activeCount} aktiv slayd növbə ilə göstərilir.",
            Stats:
            [
                new("Aktiv", activeCount.ToString()),
                new("Deaktiv", inactiveCount.ToString())
            ],
            ActionText: "Saytda bax",
            ActionUrl: Url.Action("Index", "Home", new { area = "" }) ?? "/",
            ActionNewTab: true,
            SceneName: "Slider",
            SceneData: new VitrinSceneDataVM
            {
                ActiveSlides = activeCount
            }));

        return View(items);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Content.Edit)]
    public IActionResult Create()
    {
        return View(new SliderItemVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Content.Edit)]
    public Task<IActionResult> Create(SliderItemVM model, CancellationToken ct)
    {
        if (model.ImageFile == null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), "Slayd şəkli mütləq seçilməlidir.");
        }

        return this.SaveAsync(model, () => sliderService.CreateAsync(model, ct), "Slayd uğurla əlavə edildi.");
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Content.Edit)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await sliderService.GetByIdAsync(id, ct);
        return item is null ? NotFound() : View(item.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Content.Edit)]
    public Task<IActionResult> Edit(SliderItemVM model, CancellationToken ct) =>
        this.SaveAsync(model, () => sliderService.UpdateAsync(model, ct), "Slayd uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Content.Edit)]
    public Task<IActionResult> Delete(int id, CancellationToken ct) =>
        this.DeleteAsync(() => sliderService.DeleteAsync(id, ct), "Slayd uğurla silindi.");
}
