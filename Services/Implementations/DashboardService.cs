using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class DashboardService(
    AppDbContext context,
    UserManager<AppUser> userManager) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        return new DashboardViewModel
        {
            TotalCourses = await context.Courses.CountAsync(ct),
            TotalCategories = await context.Categories.CountAsync(ct),
            TotalInstructors = await context.Instructors.CountAsync(ct),
            TotalStudents = await userManager.Users.CountAsync(ct),
            TotalEnrollments = await context.Enrollments.CountAsync(ct),
            UnreadMessages = await context.ContactMessages.CountAsync(m => !m.IsRead, ct),
            RecentEnrollments = await context.Enrollments
                                             .Include(e => e.Course)
                                             .Include(e => e.AppUser)
                                             .AsNoTracking()
                                             .OrderByDescending(e => e.EnrolledAt)
                                             .Take(5)
                                             .ToListAsync(ct),
            RecentMessages = await context.ContactMessages
                                          .AsNoTracking()
                                          .OrderByDescending(m => m.CreatedAt)
                                          .Take(5)
                                          .ToListAsync(ct)
        };
    }
}
