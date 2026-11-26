using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.AdminPanel)]
public class DashboardController(IDashboardService dashboardService, AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var stats = await dashboardService.GetDashboardStatsAsync(ct);

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var prevMonthStart = monthStart.AddMonths(-1);
        var windowStart = now.Date.AddDays(-29);

        var publishedCourses = await context.Courses.CountAsync(c => c.IsPublished, ct);

        var thisMonthEnrollments = await context.Enrollments.CountAsync(e => e.EnrolledAt >= monthStart, ct);
        var lastMonthEnrollments = await context.Enrollments.CountAsync(
            e => e.EnrolledAt >= prevMonthStart && e.EnrolledAt < monthStart, ct);

        var monthDailyCounts = await context.Enrollments
            .AsNoTracking()
            .Where(e => e.EnrolledAt >= monthStart)
            .GroupBy(e => e.EnrolledAt.Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var topMonthDay = monthDailyCounts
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

        var emptyCategories = await context.Categories
            .Where(c => c.IsActive && !c.Courses.Any())
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name })
            .ToListAsync(ct);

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

        int? oldestUnreadDays = oldestUnreadAt.HasValue
            ? Math.Max(0, (int)(now.Date - oldestUnreadAt.Value.Date).TotalDays)
            : null;

        // 30-day enrollment heatmap grouped by CourseId & Date
        var recentEnrollmentCounts = await context.Enrollments
            .Where(e => e.EnrolledAt >= windowStart)
            .GroupBy(e => new { e.CourseId, Day = e.EnrolledAt.Date })
            .Select(g => new { g.Key.CourseId, g.Key.Day, Count = g.Count() })
            .ToListAsync(ct);

        var countLookup = recentEnrollmentCounts.ToDictionary(
            x => (x.CourseId, x.Day),
            x => x.Count);

        var coursesForHeatmap = await context.Courses
            .AsNoTracking()
            .OrderByDescending(c => c.StudentCount)
            .Take(5)
            .Select(c => new { c.Id, c.Title })
            .ToListAsync(ct);

        var days = Enumerable.Range(0, 30)
            .Select(offset => windowStart.AddDays(offset))
            .Select(d => new HeatmapDayVM(
                d.Day,
                d.Day == 1,
                d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                d))
            .ToList();

        var heatmapRows = coursesForHeatmap.Select(c =>
        {
            var counts = days.Select(d => countLookup.GetValueOrDefault((c.Id, d.Date), 0)).ToList();
            return new HeatmapRowVM(c.Id, c.Title, counts.Sum(), counts);
        }).ToList();

        var attention = BuildAttentionItems(
            stats.UnreadMessages,
            oldestUnreadDays,
            emptyCategories.Take(2).Select(c => c.Name),
            idleInstructors.Take(2).Select(i => (i.Id, i.FullName)));

        var vm = new AdminDashboardVM
        {
            Stats = stats,
            PublishedCourses = publishedCourses,
            ThisMonthEnrollments = thisMonthEnrollments,
            LastMonthEnrollments = lastMonthEnrollments,
            TopCourseThisMonth = topCourseThisMonth,
            InstructorsWithoutCoursesCount = idleInstructors.Count,
            OldestUnreadDays = oldestUnreadDays,
            Days = days,
            HeatmapRows = heatmapRows,
            AttentionItems = attention
        };

        var dashAsideSummary = topMonthDay is not null
            ? $"Bu ayın ən çox yazılma olan günü: {topMonthDay.Day.Day} {AdminFormattingExtensions.AzMonths[topMonthDay.Day.Month - 1]} ({topMonthDay.Count} yazılma)."
            : "Bu ay hələ yazılma yoxdur.";

        this.SetAside(new AsideCardVM(
            Image: "dashboard.webp",
            Title: "Bu ay",
            Summary: dashAsideSummary,
            Stats:
            [
                new("Bu ay", thisMonthEnrollments.ToString()),
                new("Ötən ay", lastMonthEnrollments.ToString()),
                new("Aktiv kurs", publishedCourses.ToString())
            ],
            SceneName: "Dashboard",
            SceneData: new VitrinSceneDataVM
            {
                CalendarLevels = calendarLevels,
                CalendarTodayCell = todayCell
            }));

        return View(vm);
    }

    /// <summary>
    /// 35-cell (5 weeks, Monday first) activity calendar of the current month.
    /// Each cell is -1 outside the month, 0 for no enrollments, otherwise 1-4 relative to the busiest day.
    /// </summary>
    private static (List<int> Levels, int TodayCell) BuildCalendar(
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

    private List<DashboardAttentionItemVM> BuildAttentionItems(
        int unreadMessages,
        int? oldestUnreadDays,
        IEnumerable<string> emptyCategoryNames,
        IEnumerable<(int Id, string FullName)> idleInstructors)
    {
        var items = new List<DashboardAttentionItemVM>();
        if (unreadMessages > 0)
        {
            var ageText = oldestUnreadDays is > 0 ? $" Ən köhnəsi {oldestUnreadDays} gündür açılmayıb." : string.Empty;
            items.Add(new DashboardAttentionItemVM(
                $"{unreadMessages} müraciət cavab gözləyir.{ageText}",
                "Müraciətlər",
                Url.Action("Index", "Messages", new { area = "Admin" })!,
                IsUrgent: true));
        }

        items.AddRange(emptyCategoryNames.Select(name => new DashboardAttentionItemVM(
            $"{name} kateqoriyasında hələ kurs yoxdur, saytda boş görünür.",
            "Kurs əlavə et",
            Url.Action("Create", "Courses", new { area = "Admin" })!,
            IsUrgent: false)));

        items.AddRange(idleInstructors.Select(i => new DashboardAttentionItemVM(
            $"{i.FullName} heç bir kursa bağlı deyil.",
            "Təlimçini aç",
            Url.Action("Edit", "Instructors", new { area = "Admin", id = i.Id })!,
            IsUrgent: false)));

        return items;
    }
}
