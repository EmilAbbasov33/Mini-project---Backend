using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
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

    public async Task<OperationResult> UpdateAsync(SiteSettingInputModel model, CancellationToken ct = default)
    {
        var setting = await context.SiteSettings.FirstOrDefaultAsync(ct);
        if (setting == null)
        {
            setting = new SiteSetting();
            context.SiteSettings.Add(setting);
        }

        using var image = await ImageReplacement.BeginAsync(
            fileService,
            model.AboutImageFile,
            setting.AboutImageUrl,
            ImageFolder,
            ct);

        setting.AboutImageUrl = image.Url ?? setting.AboutImageUrl;
        model.ApplyTo(setting);

        await context.SaveChangesAsync(ct);
        image.Commit();

        cache.Remove(CacheKey);
        return OperationResult.Success();
    }
}
