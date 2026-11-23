using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class SliderService(AppDbContext context, IFileService fileService) : ISliderService
{
    private const string ImageFolder = "slider";

    public async Task<IReadOnlyList<SliderItem>> GetActiveAsync(CancellationToken ct = default) =>
        await context.SliderItems
                     .AsNoTracking()
                     .Where(s => s.IsActive)
                     .OrderBy(s => s.DisplayOrder)
                     .ThenBy(s => s.Id)
                     .ToListAsync(ct);

    public async Task<IReadOnlyList<SliderItem>> GetAllAsync(CancellationToken ct = default) =>
        await context.SliderItems
                     .AsNoTracking()
                     .OrderBy(s => s.DisplayOrder)
                     .ThenBy(s => s.Id)
                     .ToListAsync(ct);

    public async Task<SliderItem?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await context.SliderItems.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<OperationResult> CreateAsync(SliderItemInputModel model, CancellationToken ct = default)
    {
        if (model.ImageFile == null)
        {
            return OperationResult.Failure("Slayd şəkli mütləq seçilməlidir.");
        }

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, currentUrl: null, ImageFolder, ct);
        var item = new SliderItem { ImageUrl = image.Url ?? string.Empty };
        model.ApplyTo(item);

        context.SliderItems.Add(item);
        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(SliderItemInputModel model, CancellationToken ct = default)
    {
        var item = await context.SliderItems.FirstOrDefaultAsync(s => s.Id == model.Id, ct);
        if (item == null)
        {
            return OperationResult.NotFound("Slayd tapılmadı.");
        }

        using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, item.ImageUrl, ImageFolder, ct);
        model.ApplyTo(item);
        item.ImageUrl = image.Url ?? item.ImageUrl;

        await context.SaveChangesAsync(ct);
        image.Commit();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await context.SliderItems.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (item == null)
        {
            return OperationResult.NotFound("Slayd tapılmadı.");
        }

        context.SliderItems.Remove(item);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(item.ImageUrl);
        return OperationResult.Success();
    }
}
