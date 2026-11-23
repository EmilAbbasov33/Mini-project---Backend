using ElearningMvc.Extensions;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.Users.Manage)]
public class UsersController(IUserManagementService userService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await userService.GetAllUsersWithRolesAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> ManageRoles(string id)
    {
        var model = await userService.GetUserRolesForManagementAsync(id);
        if (model == null) return NotFound();

        return View(model);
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
