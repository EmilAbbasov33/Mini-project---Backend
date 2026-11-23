using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;

namespace ElearningMvc.Services.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategorySummary>> GetAllCategoriesAsync(bool activeOnly = false, CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateCategoryAsync(CategoryInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateCategoryAsync(CategoryInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteCategoryAsync(int id, CancellationToken ct = default);
}
