using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Helpers.Extensions;

public static class EnrollmentQueryExtensions
{
    public static async Task<IReadOnlyList<ProfileCourseVM>> ToProfileCoursesAsync(
        this IQueryable<Enrollment> query, CancellationToken ct = default)
    {
        var rows = await query
            .Select(e => new
            {
                e.CourseId,
                e.Course!.Title,
                Instructors = e.Course.Instructors.OrderBy(i => i.Id).Select(i => i.FullName).ToList(),
                e.EnrolledAt,
                e.Status
            })
            .ToListAsync(ct);

        return rows
            .Select(e => new ProfileCourseVM(e.CourseId, e.Title, string.Join(", ", e.Instructors), e.EnrolledAt, e.Status))
            .ToList();
    }
}
