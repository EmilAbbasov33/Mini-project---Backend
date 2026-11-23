using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface ISliderService
{
    Task<IReadOnlyList<SliderItem>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<SliderItem>> GetAllAsync(CancellationToken ct = default);
    Task<SliderItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateAsync(SliderItemInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(SliderItemInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
