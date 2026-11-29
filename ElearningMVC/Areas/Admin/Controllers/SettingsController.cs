using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Settings.View)]
public class SettingsController(ISiteSettingsService settingsService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Edit(CancellationToken ct)
    {
        var setting = await settingsService.GetAsync(ct);
        var model = setting.ToViewModel();
        SetSettingsAside(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Settings.Edit)]
    public Task<IActionResult> Edit(SiteSettingVM model, CancellationToken ct) =>
        this.SaveAsync(
            model,
            () => settingsService.UpdateAsync(model, ct),
            "Sayt ayarları uğurla yeniləndi.",
            reload: () =>
            {
                SetSettingsAside(model);
                return Task.CompletedTask;
            },
            redirectAction: nameof(Edit));

    private void SetSettingsAside(SiteSettingVM model)
    {
        string?[] fields =
        [
            model.Phone,
            model.Email,
            model.Address,
            model.TwitterUrl,
            model.FacebookUrl,
            model.YoutubeUrl,
            model.LinkedinUrl
        ];
        var filled = fields.Count(f => !string.IsNullOrWhiteSpace(f));
        var empty = fields.Length - filled;

        this.SetAside(new AsideCardVM(
            Image: "settings.webp",
            Title: "Footer önizləməsi",
            Summary: empty > 0 ? $"{empty} əlaqə sahəsi boşdur." : "Bütün əlaqə məlumatları doludur.",
            Stats:
            [
                new("Doldurulub", filled.ToString()),
                new("Boş", empty.ToString())
            ],
            IsLiveSettings: true,
            SceneName: "Settings",
            SceneData: new VitrinSceneDataVM
            {
                HasPhone = !string.IsNullOrWhiteSpace(model.Phone),
                HasEmail = !string.IsNullOrWhiteSpace(model.Email),
                HasAddress = !string.IsNullOrWhiteSpace(model.Address),
                HasTwitter = !string.IsNullOrWhiteSpace(model.TwitterUrl),
                HasFacebook = !string.IsNullOrWhiteSpace(model.FacebookUrl),
                HasYoutube = !string.IsNullOrWhiteSpace(model.YoutubeUrl),
                HasLinkedin = !string.IsNullOrWhiteSpace(model.LinkedinUrl)
            }));
    }
}
