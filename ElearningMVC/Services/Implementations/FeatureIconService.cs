using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class FeatureIconService(AppDbContext context, IFileService fileService) : IFeatureIconService
{
    private const string ImageFolder = "feature-icons";

    public async Task<IReadOnlyList<FeatureIcon>> GetAllAsync(CancellationToken ct = default) =>
        await context.FeatureIcons.AsNoTracking().OrderBy(i => i.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<FeatureIconItemVM>> GetItemsAsync(CancellationToken ct = default) =>
        await context.FeatureIcons
            .AsNoTracking()
            .OrderBy(i => i.Id)
            .Select(i => new FeatureIconItemVM(i.Id, i.Name, i.ImageUrl, context.FeatureCards.Count(c => c.FeatureIconId == i.Id)))
            .ToListAsync(ct);

    public async Task<OperationResult> CreateAsync(FeatureIconVM model, CancellationToken ct = default)
    {
        var url = await fileService.UploadFileAsync(model.ImageFile!, ImageFolder, ct);
        try
        {
            context.FeatureIcons.Add(new FeatureIcon { Name = model.Name.Trim(), ImageUrl = url });
            await context.SaveChangesAsync(ct);
        }
        catch
        {
            fileService.DeleteFile(url);
            throw;
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var icon = await context.FeatureIcons.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (icon == null)
        {
            return OperationResult.NotFound("İkon tapılmadı.");
        }

        if (await context.FeatureCards.AnyAsync(c => c.FeatureIconId == id, ct))
        {
            return OperationResult.Failure("Bu ikon kartlarda istifadə olunur. Əvvəlcə həmin kartlarda başqa ikon seçin.");
        }

        context.FeatureIcons.Remove(icon);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(icon.ImageUrl);
        return OperationResult.Success();
    }
}