using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface IFeatureCardService
{
    Task<IReadOnlyList<FeatureCard>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<FeatureCard>> GetAllAsync(CancellationToken ct = default);
    Task<FeatureCard?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateAsync(FeatureCardInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(FeatureCardInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
