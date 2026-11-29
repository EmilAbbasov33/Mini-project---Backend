using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Content.View)]
public class FeaturesController(IFeatureCardService featureService, IFeatureIconService iconService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = (await featureService.GetAllAsync(ct)).ToList();
        var activeCount = items.Count(f => f.IsActive);
        ViewData["FeatureIcons"] = await iconService.GetAllAsync(ct);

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

    /// <summary>Saves the whole board at once: content, order, visibility, new and removed cards.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Content.Edit)]
    public async Task<IActionResult> Save(FeatureBoardVM model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.FlashError(FirstErrorMessage());
            return RedirectToAction(nameof(Index));
        }

        var result = await featureService.SaveBoardAsync(model, ct);
        if (result.Succeeded)
            this.FlashSuccess("Üstünlük blokları saxlanıldı.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index));
    }

    // ---- icon library

    [HttpGet]
    public async Task<IActionResult> Icons(CancellationToken ct) => View(await iconService.GetItemsAsync(ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Content.Edit)]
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
    [Authorize(Policy = Permissions.Content.Edit)]
    public Task<IActionResult> DeleteIcon(int id, CancellationToken ct) =>
        this.DeleteAsync(() => iconService.DeleteAsync(id, ct), "İkon silindi.", nameof(Icons));

    /// <summary>The first validation message, prefixed with the block it belongs to ("Blok 3: ...").</summary>
    private string FirstErrorMessage()
    {
        const string prefix = "Cards[";
        foreach (var (key, entry) in ModelState)
        {
            if (entry.Errors.Count == 0)
            {
                continue;
            }

            var message = entry.Errors[0].ErrorMessage;
            var end = key.IndexOf(']');
            if (key.StartsWith(prefix, StringComparison.Ordinal) && end > prefix.Length
                && int.TryParse(key.AsSpan(prefix.Length, end - prefix.Length), out var index))
            {
                return $"Blok {index + 1}: {message}";
            }

            return message;
        }

        return "Məlumatlar düzgün deyil.";
    }
}