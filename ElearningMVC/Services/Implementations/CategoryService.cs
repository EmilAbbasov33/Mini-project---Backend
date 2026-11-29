using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.Mapping;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class CategoryService(AppDbContext context, IFileService fileService) : ICategoryService
{
    private const string ImageFolder = "categories";

    public async Task<IReadOnlyList<CategoryListItemVM>> GetAllCategoriesAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = context.Categories.AsQueryable();
        if (activeOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListItemVM(
                c.Id,
                c.Name,
                c.Description,
                c.ImageUrl,
                c.IsActive,
                activeOnly ? c.Courses.Count(course => course.IsPublished) : c.Courses.Count))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<CategoryListItemVM>> GetShowcaseCategoriesAsync(int count, CancellationToken ct = default) =>
        await context.Categories
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Courses.Count(course => course.IsPublished))
            .ThenBy(c => c.Name)
            .Take(count)
            .Select(c => new CategoryListItemVM(
                c.Id,
                c.Name,
                c.Description,
                c.ImageUrl,
                c.IsActive,
                c.Courses.Count(course => course.IsPublished)))
            .ToListAsync(ct);

    public async Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default) =>
        await context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<OperationResult> CreateCategoryAsync(CategoryVM model, CancellationToken ct = default)
    {
        var category = new Category();
        model.ApplyTo(category);

        context.Categories.Add(category);

        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, currentUrl: null, ImageFolder,
            url => category.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateCategoryAsync(CategoryVM model, CancellationToken ct = default)
    {
        var category = await context.Categories.FindAsync([model.Id], ct);
        if (category == null) return OperationResult.NotFound("Kateqoriya tapılmadı.");

        model.ApplyTo(category);

        await ImageReplacement.SaveWithImageAsync(
            fileService, model.ImageFile, category.ImageUrl, ImageFolder,
            url => category.ImageUrl = url, () => context.SaveChangesAsync(ct), ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var category = await context.Categories.FindAsync([id], ct);
        if (category == null) return OperationResult.NotFound("Kateqoriya tapılmadı.");

        category.IsActive = isActive;
        await context.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        var category = await context.Categories.FindAsync([id], ct);
        if (category == null || await context.Courses.AnyAsync(c => c.CategoryId == id, ct))
        {
            return OperationResult.Failure("Kateqoriya silinə bilməz (daxilində kurslar mövcuddur və ya tapılmadı).");
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(ct);
        fileService.DeleteFile(category.ImageUrl);
        return OperationResult.Success();
    }
}
