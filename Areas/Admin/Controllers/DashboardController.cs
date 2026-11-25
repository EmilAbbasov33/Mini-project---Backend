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

        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        var monthMaxCount = monthDailyCounts.Select(x => x.Count).DefaultIfEmpty(0).Max();
        var monthDayLookup = monthDailyCounts.ToDictionary(x => x.Day.Day, x => x.Count);
        var startOffset = Math.Min(((int)monthStart.DayOfWeek + 6) % 7, 35 - daysInMonth);
        var calendarLevels = new List<int>(35);
        for (var slot = 0; slot < 35; slot++)
        {
            var dayNum = slot - startOffset + 1;
            if (dayNum < 1 || dayNum > daysInMonth)
            {
                calendarLevels.Add(-1);
            }
            else
            {
                var cnt = monthDayLookup.GetValueOrDefault(dayNum, 0);
                var lvl = (cnt <= 0 || monthMaxCount <= 0)
                    ? 0
                    : Math.Clamp((int)Math.Ceiling(cnt * 4.0 / monthMaxCount), 1, 4);
                calendarLevels.Add(lvl);
            }
        }
        var todayCell = startOffset + now.Day - 1;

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

        var attention = new List<DashboardAttentionItemVM>();
        if (stats.UnreadMessages > 0)
        {
            var ageText = oldestUnreadDays is > 0
                ? $" Ən köhnəsi {oldestUnreadDays} gündür açılmayıb."
                : string.Empty;
            attention.Add(new DashboardAttentionItemVM(
                $"{stats.UnreadMessages} müraciət cavab gözləyir.{ageText}",
                "Müraciətlər",
                Url.Action("Index", "Messages", new { area = "Admin" })!,
                IsUrgent: true));
        }

        foreach (var cat in emptyCategories.Take(2))
        {
            attention.Add(new DashboardAttentionItemVM(
                $"{cat.Name} kateqoriyasında hələ kurs yoxdur, saytda boş görünür.",
                "Kurs əlavə et",
                Url.Action("Create", "Courses", new { area = "Admin" })!,
                IsUrgent: false));
        }

        foreach (var ins in idleInstructors.Take(2))
        {
            attention.Add(new DashboardAttentionItemVM(
                $"{ins.FullName} heç bir kursa bağlı deyil.",
                "Təlimçini aç",
                Url.Action("Edit", "Instructors", new { area = "Admin", id = ins.Id })!,
                IsUrgent: false));
        }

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
}
