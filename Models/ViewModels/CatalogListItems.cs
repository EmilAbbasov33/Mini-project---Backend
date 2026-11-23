namespace ElearningMvc.Models.ViewModels;

/// <summary>Category row with its course count computed in SQL (no course rows are loaded).</summary>
public sealed record CategorySummary(int Id, string Name, string? Description, bool IsActive, int CourseCount);

/// <summary>Admin list row for an instructor with its course count computed in SQL.</summary>
public sealed record InstructorListItem(
    int Id,
    string FullName,
    string Designation,
    string? ImageUrl,
    string? FacebookUrl,
    string? TwitterUrl,
    string? InstagramUrl,
    int CourseCount,
    bool ShowOnHomePage = true);

/// <summary>Input for the _RatingStars partial: <paramref name="Tag"/> is the element used per star ("small" or "i").</summary>
public sealed record RatingStarsModel(double Rating, string Tag, string ExtraCss = "");
