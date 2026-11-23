using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class CategoryService(AppDbContext context) : ICategoryService
{
    public async Task<IReadOnlyList<CategorySummary>> GetAllCategoriesAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = context.Categories.AsQueryable();
        if (activeOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CategorySummary(
                c.Id,
                c.Name,
                c.Description,
                c.IsActive,
                activeOnly ? c.Courses.Count(course => course.IsPublished) : c.Courses.Count))
            .ToListAsync(ct);
    }

    public async Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default) =>
        await context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<OperationResult> CreateCategoryAsync(CategoryInputModel model, CancellationToken ct = default)
    {
        var category = new Category();
        model.ApplyTo(category);

        context.Categories.Add(category);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateCategoryAsync(CategoryInputModel model, CancellationToken ct = default)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == model.Id, ct);
        if (category == null) return OperationResult.NotFound("Kateqoriya tapılmadı.");

        model.ApplyTo(category);

        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (category == null || await context.Courses.AnyAsync(c => c.CategoryId == id, ct))
        {
            return OperationResult.Failure("Kateqoriya silinə bilməz (daxilində kurslar mövcuddur və ya tapılmadı).");
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
