using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class DashboardService(
    AppDbContext context,
    UserManager<AppUser> userManager) : IDashboardService
{
    public async Task<DashboardVM> GetDashboardStatsAsync(CancellationToken ct = default) => new()
    {
        TotalCourses = await context.Courses.CountAsync(ct),
        TotalInstructors = await context.Instructors.CountAsync(ct),
        TotalStudents = await userManager.Users.CountAsync(ct),
        UnreadMessages = await context.ContactMessages.CountAsync(m => !m.IsRead, ct),
        RecentEnrollments = await context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.AppUser)
            .AsNoTracking()
            .OrderByDescending(e => e.EnrolledAt)
            .Take(5)
            .ToListAsync(ct)
    };
}
