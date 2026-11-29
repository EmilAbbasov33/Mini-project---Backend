using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IFeatureIconService
{
    Task<IReadOnlyList<FeatureIcon>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<FeatureIconItemVM>> GetItemsAsync(CancellationToken ct = default);
    Task<OperationResult> CreateAsync(FeatureIconVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}