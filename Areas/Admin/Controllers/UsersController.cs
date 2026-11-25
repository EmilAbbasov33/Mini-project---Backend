using System.Security.Claims;
using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Users.Manage)]
public class UsersController(
    IUserManagementService userService,
    IRoleService roleService,
    AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, CancellationToken ct = default)
    {
        var allUsers = (await userService.GetAllUsersWithRolesAsync()).ToList();
        var roles = (await roleService.GetAllRolesAsync()).ToList();

        var totalUsersCount = allUsers.Count;
        var noRoleCount = allUsers.Count(u => u.Roles.Count == 0);
        var orderedRoles = roles.OrderByDescending(r => r.UsersCount).ThenBy(r => r.Name).ToList();
        var userStats = orderedRoles.Take(3)
            .Select(r => new AsideStatVM(r.Name, r.UsersCount.ToString()))
            .ToList();
        if (orderedRoles.Count > 3)
        {
            userStats.Add(new AsideStatVM("Digər", orderedRoles.Skip(3).Sum(r => r.UsersCount).ToString()));
        }
        if (noRoleCount > 0)
        {
            userStats.Add(new AsideStatVM("Rolsuz", noRoleCount.ToString()));
        }

        var activeRolesCount = orderedRoles.Count(r => r.UsersCount > 0);

        this.SetAside(new AsideCardVM(
            Image: "users.webp",
            Title: "Vəsiqələr",
            Summary: $"Saytda {totalUsersCount} qeydiyyatlı istifadəçi var.",
            Stats: userStats,
            SceneName: "Users",
            SceneData: new VitrinSceneDataVM
            {
                ActiveUserRolesCount = activeRolesCount
            }));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            allUsers = allUsers
                .Where(u =>
                    u.FullName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(s, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var enrollmentCounts = await context.Enrollments
            .GroupBy(e => e.AppUserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count, ct);

        var vm = new AdminUserListVM
        {
            Users = allUsers,
            AvailableRoles = roles,
            EnrollmentCounts = enrollmentCounts,
            Search = search,
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            IsActorSuperAdmin = User.IsInRole(nameof(Roles.SuperAdmin))
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> ManageRoles(string id)
    {
        var model = await userService.GetUserRolesForManagementAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManageRoles(string userId, List<string> selectedRoles)
    {
        var (success, error) = await userService.UpdateUserRolesAsync(userId, selectedRoles, User);
        if (!success)
        {
            this.FlashError(error ?? "Rollar yenilənərkən xəta baş verdi.");
            return RedirectToAction(nameof(ManageRoles), new { id = userId });
        }

        this.FlashSuccess("İstifadəçi rolları uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }
}
