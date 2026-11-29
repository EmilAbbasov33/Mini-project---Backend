using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class FeatureCardService(AppDbContext context) : IFeatureCardService
{
    public async Task<IReadOnlyList<FeatureCard>> GetActiveAsync(CancellationToken ct = default) =>
        await context.FeatureCards
                     .AsNoTracking()
                     .Include(f => f.FeatureIcon)
                     .Where(f => f.IsActive)
                     .OrderBy(f => f.DisplayOrder)
                     .ThenBy(f => f.Id)
                     .ToListAsync(ct);

    public async Task<IReadOnlyList<FeatureCard>> GetAllAsync(CancellationToken ct = default) =>
        await context.FeatureCards
                     .AsNoTracking()
                     .Include(f => f.FeatureIcon)
                     .OrderBy(f => f.DisplayOrder)
                     .ThenBy(f => f.Id)
                     .ToListAsync(ct);

    public async Task<OperationResult> SaveBoardAsync(FeatureBoardVM model, CancellationToken ct = default)
    {
        if (model.Cards.Count > FeatureBoardVM.MaxCards)
        {
            return OperationResult.Failure($"Ən çox {FeatureBoardVM.MaxCards} blok saxlamaq olar.");
        }

        var existingIds = model.Cards.Where(c => c.Id > 0).Select(c => c.Id).ToList();
        if (existingIds.Count != existingIds.Distinct().Count())
        {
            return OperationResult.Failure("Eyni blok iki dəfə göndərilib. Səhifəni yeniləyib yenidən cəhd edin.");
        }

        var wantedIcons = model.Cards.Select(c => c.FeatureIconId).Distinct().ToList();
        var foundIcons = await context.FeatureIcons.CountAsync(i => wantedIcons.Contains(i.Id), ct);
        if (foundIcons != wantedIcons.Count)
        {
            return OperationResult.Failure("Seçilən ikon tapılmadı.");
        }

        var cards = await context.FeatureCards.ToListAsync(ct);

        context.FeatureCards.RemoveRange(cards.Where(c => model.DeletedIds.Contains(c.Id) && !existingIds.Contains(c.Id)));

        for (var i = 0; i < model.Cards.Count; i++)
        {
            var vm = model.Cards[i];
            vm.DisplayOrder = i + 1;

            if (vm.Id == 0)
            {
                var created = new FeatureCard();
                vm.ApplyTo(created);
                context.FeatureCards.Add(created);
                continue;
            }

            var card = cards.FirstOrDefault(c => c.Id == vm.Id);
            if (card == null)
            {
                return OperationResult.NotFound("Üstünlük kartı tapılmadı. Səhifəni yeniləyib yenidən cəhd edin.");
            }

            vm.ApplyTo(card);
        }

        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}