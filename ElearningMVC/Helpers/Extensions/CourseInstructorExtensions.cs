using ElearningMvc.Models.Entities;

namespace ElearningMvc.Helpers.Extensions;

public static class CourseInstructorExtensions
{
    /// <summary>All instructor names separated by commas ("" when the course has none).</summary>
    public static string InstructorNames(this Course course) =>
        string.Join(", ", course.Instructors.OrderBy(i => i.Id).Select(i => i.FullName));

    /// <summary>The first instructor plus "+N" for the others; null when there is none (small course card).</summary>
    public static string? InstructorsShort(this Course course)
    {
        var names = course.Instructors.OrderBy(i => i.Id).Select(i => i.FullName).ToList();
        return names.Count switch
        {
            0 => null,
            1 => names[0],
            _ => $"{names[0]} +{names.Count - 1}"
        };
    }
}