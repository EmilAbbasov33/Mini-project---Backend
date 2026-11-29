using System.Security.Claims;
using ElearningMvc.Data;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Users.View)]
public class UsersController(
    IUserManagementService userService,
    IRoleService roleService,
    AppDbContext context,
    IAuthorizationService authorization) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, string? status = null, CancellationToken ct = default)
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

        // Tab counts always describe everybody, whatever the search or the selected tab.
        var activeCount = allUsers.Count(u => u.State is AccountState.Active or AccountState.AutoLocked);
        var frozenCount = allUsers.Count(u => u.State == AccountState.Frozen);
        var bannedCount = allUsers.Count(u => u.State == AccountState.Banned);
        var normalizedStatus = status is "active" or "frozen" or "banned" ? status : null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            allUsers = allUsers
                .Where(u =>
                    u.FullName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(s, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        allUsers = normalizedStatus switch
        {
            "active" => allUsers.Where(u => u.State is AccountState.Active or AccountState.AutoLocked).ToList(),
            "frozen" => allUsers.Where(u => u.State == AccountState.Frozen).ToList(),
            "banned" => allUsers.Where(u => u.State == AccountState.Banned).ToList(),
            _ => allUsers
        };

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
            IsActorSuperAdmin = User.IsInRole(nameof(Roles.SuperAdmin)),
            CanRestrict = (await authorization.AuthorizeAsync(User, Permissions.Users.Restrict)).Succeeded,
            Status = normalizedStatus,
            AllCount = totalUsersCount,
            ActiveCount = activeCount,
            FrozenCount = frozenCount,
            BannedCount = bannedCount
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var model = await userService.GetUserDetailsAsync(id);
        if (model is null) return NotFound();

        var isSelf = model.Id == User.FindFirstValue(ClaimTypes.NameIdentifier);
        var mayRestrict = (await authorization.AuthorizeAsync(User, Permissions.Users.Restrict)).Succeeded;

        model.IsSelf = isSelf;
        model.CanSeeRestrictions = mayRestrict;
        model.CanRestrict = mayRestrict && !isSelf
            && (User.IsInRole(nameof(Roles.SuperAdmin)) || !model.Roles.Contains(nameof(Roles.SuperAdmin)));

        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Users.Restrict)]
    public async Task<IActionResult> Restrict(string id)
    {
        if (!await MayTargetAsync(id)) return Forbid();

        var page = await userService.GetRestrictionPageAsync(id);
        return page is null ? NotFound() : View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Users.Restrict)]
    public async Task<IActionResult> Restrict(RestrictUserVM model)
    {
        if (ModelState.IsValid)
        {
            var result = await userService.RestrictAsync(model, User);
            if (result.Succeeded)
            {
                this.FlashSuccess(model.Type == RestrictionType.Ban ? "Hesab banlandı." : "Hesab donduruldu.");
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage);
        }

        var page = await userService.GetRestrictionPageAsync(model.UserId);
        if (page is null) return NotFound();

        page.Form = model;
        return View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Users.Restrict)]
    public async Task<IActionResult> Lift(string id)
    {
        var result = await userService.LiftRestrictionAsync(id, User);
        if (result.Succeeded)
            this.FlashSuccess("Hesab yenidən aktivləşdirildi.");
        else
            this.FlashError(result.ErrorMessage);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Users.Edit)]
    public async Task<IActionResult> ManageRoles(string id)
    {
        if (!await MayTargetAsync(id)) return Forbid();

        var model = await userService.GetUserRolesForManagementAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Permissions.Users.Edit)]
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

    /// <summary>Same rule the POST actions enforce: not yourself, and only SuperAdmin may touch a SuperAdmin.</summary>
    private async Task<bool> MayTargetAsync(string id)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier)) return false;

        var target = await userService.GetUserDetailsAsync(id);
        return target is null
            || User.IsInRole(nameof(Roles.SuperAdmin))
            || !target.Roles.Contains(nameof(Roles.SuperAdmin));
    }
}
