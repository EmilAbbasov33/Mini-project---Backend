using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ElearningMvc.Services.Implementations;

public class SiteSettingsService(
    AppDbContext context,
    IMemoryCache cache,
    IFileService fileService) : ISiteSettingsService
{
    private const string CacheKey = "site-settings";
    private const string ImageFolder = "about";
    private const string LogoFolder = "logo";

    public async Task<SiteSetting> GetAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(CacheKey, out SiteSetting? cached) && cached != null)
        {
            return cached;
        }

        var setting = await context.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        setting ??= new SiteSetting();

        cache.Set(CacheKey, setting, TimeSpan.FromHours(1));
        return setting;
    }

    public async Task<OperationResult> UpdateAsync(SiteSettingVM model, CancellationToken ct = default)
    {
        var setting = await context.SiteSettings.FirstOrDefaultAsync(ct);
        if (setting == null)
        {
            setting = new SiteSetting();
            context.SiteSettings.Add(setting);
        }

        model.ApplyTo(setting);

        // "Remove" without a new file clears the logo; the file itself is deleted only after a successful save.
        var removedLogoUrl = model.RemoveLogo && model.LogoFile == null ? setting.LogoUrl : null;
        if (removedLogoUrl != null)
            setting.LogoUrl = null;

        // Nested so both images and the row are saved together; each step cleans up its own upload on failure.
        await ImageReplacement.SaveWithImageAsync(
            fileService, model.LogoFile, setting.LogoUrl, LogoFolder, url => setting.LogoUrl = url,
            () => ImageReplacement.SaveWithImageAsync(
                fileService, model.AboutImageFile, setting.AboutImageUrl, ImageFolder,
                url => setting.AboutImageUrl = url ?? setting.AboutImageUrl, () => context.SaveChangesAsync(ct), ct),
            ct);

        fileService.DeleteFile(removedLogoUrl);
        cache.Remove(CacheKey);
        return OperationResult.Success();
    }
}
