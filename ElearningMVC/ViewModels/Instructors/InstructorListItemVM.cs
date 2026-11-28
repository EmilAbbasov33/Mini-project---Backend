namespace ElearningMvc.ViewModels.Instructors;

/// <summary>Admin list row for an instructor with its course count computed in SQL.</summary>
public sealed record InstructorListItemVM(
    int Id,
    string FullName,
    string Designation,
    string? ImageUrl,
    string? FacebookUrl,
    string? TwitterUrl,
    string? InstagramUrl,
    int CourseCount,
    bool ShowOnHomePage = true);
