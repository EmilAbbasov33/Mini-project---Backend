using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryListItemVM>> GetAllCategoriesAsync(bool activeOnly = false, CancellationToken ct = default);
    /// <summary>Active categories with the most published courses, for the home and courses page showcase.</summary>
    Task<IReadOnlyList<CategoryListItemVM>> GetShowcaseCategoriesAsync(int count, CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateCategoryAsync(CategoryVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateCategoryAsync(CategoryVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteCategoryAsync(int id, CancellationToken ct = default);
    /// <summary>Shows or hides a category on the site without opening the edit form.</summary>
    Task<OperationResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);
}
