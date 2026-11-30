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
                ChosenInstructor = e.Instructor != null ? e.Instructor.FullName : null,
                Instructors = e.Course.Instructors.OrderBy(i => i.Id).Select(i => i.FullName).ToList(),
                e.EnrolledAt,
                e.Status
            })
            .ToListAsync(ct);

        // The chosen instructor; older enrollments without one still list every instructor of the course.
        return rows
            .Select(e => new ProfileCourseVM(e.CourseId, e.Title, e.ChosenInstructor ?? string.Join(", ", e.Instructors), e.EnrolledAt, e.Status))
            .ToList();
    }
}
