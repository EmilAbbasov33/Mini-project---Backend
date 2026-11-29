using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.AdminPanel)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var vm = await dashboardService.GetAdminDashboardAsync(ct);
        vm = vm with { AttentionItems = BuildAttentionItems(vm) };

        var dashAsideSummary = vm.BusiestDay is (var day, var count)
            ? $"Bu ayın ən çox yazılma olan günü: {day.Day} {AdminFormattingExtensions.AzMonths[day.Month - 1]} ({count} yazılma)."
            : "Bu ay hələ yazılma yoxdur.";

        this.SetAside(new AsideCardVM(
            Image: "dashboard.webp",
            Title: "Bu ay",
            Summary: dashAsideSummary,
            Stats:
            [
                new("Bu ay", vm.ThisMonthEnrollments.ToString()),
                new("Ötən ay", vm.LastMonthEnrollments.ToString()),
                new("Aktiv kurs", vm.PublishedCourses.ToString())
            ],
            SceneName: "Dashboard",
            SceneData: new VitrinSceneDataVM
            {
                CalendarLevels = vm.CalendarLevels,
                CalendarTodayCell = vm.CalendarTodayCell
            }));

        return View(vm);
    }

    /// <summary>The "needs attention" list; it lives here because every item links to an admin page.</summary>
    private List<DashboardAttentionItemVM> BuildAttentionItems(AdminDashboardVM vm)
    {
        var items = new List<DashboardAttentionItemVM>();
        if (vm.Stats.UnreadMessages > 0)
        {
            var ageText = vm.OldestUnreadDays is > 0 ? $" Ən köhnəsi {vm.OldestUnreadDays} gündür açılmayıb." : string.Empty;
            items.Add(new DashboardAttentionItemVM(
                $"{vm.Stats.UnreadMessages} müraciət cavab gözləyir.{ageText}",
                "Müraciətlər",
                Url.Action("Index", "Messages", new { area = "Admin" })!,
                IsUrgent: true));
        }

        items.AddRange(vm.EmptyCategoryNames.Select(name => new DashboardAttentionItemVM(
            $"{name} kateqoriyasında hələ kurs yoxdur, saytda boş görünür.",
            "Kurs əlavə et",
            Url.Action("Create", "Courses", new { area = "Admin" })!,
            IsUrgent: false)));

        items.AddRange(vm.IdleInstructors.Select(i => new DashboardAttentionItemVM(
            $"{i.FullName} heç bir kursa bağlı deyil.",
            "Təlimçini aç",
            Url.Action("Edit", "Instructors", new { area = "Admin", id = i.Id })!,
            IsUrgent: false)));

        return items;
    }
}
