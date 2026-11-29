using System.Security.Claims;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Users.View)]
public class UsersController(
    IUserManagementService userService,
    IRoleService roleService,
    IAuthorizationService authorization) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, string? status = null, CancellationToken ct = default)
    {
        var vm = await userService.GetUserListAsync(search, status, ct);
        var roles = (await roleService.GetAllRolesAsync()).ToList();
        vm = vm with
        {
            AvailableRoles = roles,
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            IsActorSuperAdmin = User.IsInRole(nameof(Roles.SuperAdmin)),
            CanRestrict = (await authorization.AuthorizeAsync(User, Permissions.Users.Restrict)).Succeeded
        };

        var orderedRoles = roles.OrderByDescending(r => r.UsersCount).ThenBy(r => r.Name).ToList();
        var userStats = orderedRoles.Take(3)
            .Select(r => new AsideStatVM(r.Name, r.UsersCount.ToString()))
            .ToList();
        if (orderedRoles.Count > 3)
        {
            userStats.Add(new AsideStatVM("Digər", orderedRoles.Skip(3).Sum(r => r.UsersCount).ToString()));
        }
        if (vm.NoRoleCount > 0)
        {
            userStats.Add(new AsideStatVM("Rolsuz", vm.NoRoleCount.ToString()));
        }

        var activeRolesCount = orderedRoles.Count(r => r.UsersCount > 0);

        this.SetAside(new AsideCardVM(
            Image: "users.webp",
            Title: "Vəsiqələr",
            Summary: $"Saytda {vm.AllCount} qeydiyyatlı istifadəçi var.",
            Stats: userStats,
            SceneName: "Users",
            SceneData: new VitrinSceneDataVM
            {
                ActiveUserRolesCount = activeRolesCount
            }));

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
        this.Flash(await userService.LiftRestrictionAsync(id, User), "Hesab yenidən aktivləşdirildi.");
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
        var result = await userService.UpdateUserRolesAsync(userId, selectedRoles, User);
        this.Flash(result, "İstifadəçi rolları uğurla yeniləndi.");
        return result.Succeeded
            ? RedirectToAction(nameof(Index))
            : RedirectToAction(nameof(ManageRoles), new { id = userId });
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
