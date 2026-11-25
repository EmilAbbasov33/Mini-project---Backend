using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Settings.Manage)]
public class SettingsController(ISiteSettingsService settingsService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Edit(CancellationToken ct)
    {
        var setting = await settingsService.GetAsync(ct);
        var model = setting.ToViewModel();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(SiteSettingVM model, CancellationToken ct) =>
        this.SaveAsync(
            model,
            () => settingsService.UpdateAsync(model, ct),
            "Sayt ayarları uğurla yeniləndi.",
            redirectAction: nameof(Edit));
}
