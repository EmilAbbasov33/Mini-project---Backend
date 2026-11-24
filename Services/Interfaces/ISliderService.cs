using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ISliderService
{
    Task<IReadOnlyList<SliderItem>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<SliderItem>> GetAllAsync(CancellationToken ct = default);
    Task<SliderItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateAsync(SliderItemVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(SliderItemVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
