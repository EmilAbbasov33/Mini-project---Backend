using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryListItemVM>> GetAllCategoriesAsync(bool activeOnly = false, CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateCategoryAsync(CategoryVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateCategoryAsync(CategoryVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteCategoryAsync(int id, CancellationToken ct = default);
}
