using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IFeatureCardService
{
    Task<IReadOnlyList<FeatureCard>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<FeatureCard>> GetAllAsync(CancellationToken ct = default);
    Task<OperationResult> SaveBoardAsync(FeatureBoardVM model, CancellationToken ct = default);
}