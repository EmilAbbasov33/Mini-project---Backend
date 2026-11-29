namespace ElearningMvc.ViewModels.Categories;

/// <summary>Category row with its course count computed in SQL (no course rows are loaded).</summary>
public sealed record CategoryListItemVM(int Id, string Name, string? Description, string? ImageUrl, bool IsActive, int CourseCount);
