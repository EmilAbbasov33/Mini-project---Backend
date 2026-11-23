namespace ElearningMvc.Models.ViewModels;

/// <summary>Category row with its course count computed in SQL (no course rows are loaded).</summary>
public sealed record CategorySummary(int Id, string Name, string? Description, string? ImageUrl, bool IsActive, int CourseCount);

/// <summary>Admin list row for an instructor with its course count computed in SQL.</summary>
public sealed record InstructorListItem(
    int Id,
    string FullName,
    string Designation,
    string? ImageUrl,
    string? FacebookUrl,
    string? TwitterUrl,
    string? InstagramUrl,
    int CourseCount);
