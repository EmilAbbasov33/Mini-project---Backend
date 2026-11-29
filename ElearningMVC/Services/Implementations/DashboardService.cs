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
    private const int HeatmapDays = 30;

    public async Task<AdminDashboardVM> GetAdminDashboardAsync(CancellationToken ct = default)
    {
        var stats = new DashboardVM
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

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var prevMonthStart = monthStart.AddMonths(-1);
        var windowStart = now.Date.AddDays(-(HeatmapDays - 1));

        var monthDailyCounts = await context.Enrollments
            .Where(e => e.EnrolledAt >= monthStart)
            .GroupBy(e => e.EnrolledAt.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var busiestDay = monthDailyCounts
            .OrderByDescending(x => x.Count)
            .ThenByDescending(x => x.Day)
            .FirstOrDefault();

        var (calendarLevels, todayCell) = BuildCalendar(
            now, monthStart, monthDailyCounts.ToDictionary(x => x.Day.Day, x => x.Count));

        var topCourseThisMonth = await context.Enrollments
            .Where(e => e.EnrolledAt >= monthStart && e.Course != null)
            .GroupBy(e => e.Course!.Title)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefaultAsync(ct);

        if (string.IsNullOrEmpty(topCourseThisMonth))
        {
            topCourseThisMonth = await context.Courses
                .Where(c => c.IsPublished)
                .OrderByDescending(c => c.StudentCount)
                .Select(c => c.Title)
                .FirstOrDefaultAsync(ct);
        }

        // Only the first two are listed, so only two are loaded.
        var emptyCategoryNames = await context.Categories
            .Where(c => c.IsActive && !c.Courses.Any())
            .OrderBy(c => c.Name)
            .Select(c => c.Name)
            .Take(2)
            .ToListAsync(ct);

        // The total is shown too; the table is small, so one query beats a COUNT plus a TOP 2.
        var idleInstructors = await context.Instructors
            .Where(i => !i.Courses.Any())
            .OrderBy(i => i.FullName)
            .Select(i => new { i.Id, i.FullName })
            .ToListAsync(ct);

        var oldestUnreadAt = await context.ContactMessages
            .Where(m => !m.IsRead)
            .OrderBy(m => m.CreatedAt)
            .Select(m => (DateTime?)m.CreatedAt)
            .FirstOrDefaultAsync(ct);

        // Enrollment heatmap of the last 30 days for the five biggest courses, grouped by course and day.
        var countLookup = await context.Enrollments
            .Where(e => e.EnrolledAt >= windowStart)
            .GroupBy(e => new { e.CourseId, Day = e.EnrolledAt.Date })
            .Select(g => new { g.Key.CourseId, g.Key.Day, Count = g.Count() })
            .ToDictionaryAsync(x => (x.CourseId, x.Day), x => x.Count, ct);

        var coursesForHeatmap = await context.Courses
            .OrderByDescending(c => c.StudentCount)
            .Take(5)
            .Select(c => new { c.Id, c.Title })
            .ToListAsync(ct);

        var days = Enumerable.Range(0, HeatmapDays)
            .Select(offset => windowStart.AddDays(offset))
            .Select(d => new HeatmapDayVM(d.Day, d.Day == 1, d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday, d))
            .ToList();

        return new AdminDashboardVM
        {
            Stats = stats,
            PublishedCourses = await context.Courses.CountAsync(c => c.IsPublished, ct),
            ThisMonthEnrollments = await context.Enrollments.CountAsync(e => e.EnrolledAt >= monthStart, ct),
            LastMonthEnrollments = await context.Enrollments.CountAsync(e => e.EnrolledAt >= prevMonthStart && e.EnrolledAt < monthStart, ct),
            TopCourseThisMonth = topCourseThisMonth,
            InstructorsWithoutCoursesCount = idleInstructors.Count,
            OldestUnreadDays = oldestUnreadAt.HasValue
                ? Math.Max(0, (int)(now.Date - oldestUnreadAt.Value.Date).TotalDays)
                : null,
            Days = days,
            HeatmapRows = coursesForHeatmap.Select(c =>
            {
                var counts = days.Select(d => countLookup.GetValueOrDefault((c.Id, d.Date))).ToList();
                return new HeatmapRowVM(c.Id, c.Title, counts.Sum(), counts);
            }).ToList(),
            EmptyCategoryNames = emptyCategoryNames,
            IdleInstructors = idleInstructors.Take(2).Select(i => (i.Id, i.FullName)).ToList(),
            CalendarLevels = calendarLevels,
            CalendarTodayCell = todayCell,
            BusiestDay = busiestDay is null ? null : (busiestDay.Day, busiestDay.Count)
        };
    }

    /// <summary>
    /// 35-cell (5 weeks, Monday first) activity calendar of the current month.
    /// Each cell is -1 outside the month, 0 for no enrollments, otherwise 1-4 relative to the busiest day.
    /// </summary>
    private static (IReadOnlyList<int> Levels, int TodayCell) BuildCalendar(
        DateTime now, DateTime monthStart, Dictionary<int, int> countsByDay)
    {
        const int cells = 35;
        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        var maxCount = countsByDay.Values.DefaultIfEmpty(0).Max();
        var startOffset = Math.Min(((int)monthStart.DayOfWeek + 6) % 7, cells - daysInMonth);

        var levels = Enumerable.Range(0, cells).Select(slot =>
        {
            var day = slot - startOffset + 1;
            if (day < 1 || day > daysInMonth) return -1;

            var count = countsByDay.GetValueOrDefault(day);
            return count <= 0 || maxCount <= 0 ? 0 : Math.Clamp((int)Math.Ceiling(count * 4.0 / maxCount), 1, 4);
        }).ToList();

        return (levels, startOffset + now.Day - 1);
    }
}
