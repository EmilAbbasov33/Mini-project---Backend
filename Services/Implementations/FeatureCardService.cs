using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class FeatureCardService(AppDbContext context) : IFeatureCardService
{
    public async Task<IReadOnlyList<FeatureCard>> GetActiveAsync(CancellationToken ct = default) =>
        await context.FeatureCards
                     .AsNoTracking()
                     .Where(f => f.IsActive)
                     .OrderBy(f => f.DisplayOrder)
                     .ThenBy(f => f.Id)
                     .ToListAsync(ct);

    public async Task<IReadOnlyList<FeatureCard>> GetAllAsync(CancellationToken ct = default) =>
        await context.FeatureCards
                     .AsNoTracking()
                     .OrderBy(f => f.DisplayOrder)
                     .ThenBy(f => f.Id)
                     .ToListAsync(ct);

    public async Task<FeatureCard?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await context.FeatureCards.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<OperationResult> CreateAsync(FeatureCardInputModel model, CancellationToken ct = default)
    {
        var card = new FeatureCard();
        model.ApplyTo(card);

        context.FeatureCards.Add(card);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(FeatureCardInputModel model, CancellationToken ct = default)
    {
        var card = await context.FeatureCards.FirstOrDefaultAsync(f => f.Id == model.Id, ct);
        if (card == null)
        {
            return OperationResult.NotFound("Üstünlük kartı tapılmadı.");
        }

        model.ApplyTo(card);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var card = await context.FeatureCards.FirstOrDefaultAsync(f => f.Id == id, ct);
        if (card == null)
        {
            return OperationResult.NotFound("Üstünlük kartı tapılmadı.");
        }

        context.FeatureCards.Remove(card);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
