using ElearningMvc.Extensions;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = ElearningMvc.Security.Permissions.Roles.Manage)]
public class RolesController(IRoleService roleService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var roles = await roleService.GetAllRolesAsync();
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new RoleInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleInputModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await roleService.CreateRoleAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Rol yaradılarkən xəta baş verdi.");
            return View(model);
        }

        this.FlashSuccess("Rol uğurla yaradıldı.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await roleService.GetRoleByIdAsync(id);
        if (role == null) return NotFound();

        var model = new RoleInputModel
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RoleInputModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await roleService.UpdateRoleAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Rol yenilənərkən xəta baş verdi.");
            return View(model);
        }

        this.FlashSuccess("Rol uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var (success, error) = await roleService.DeleteRoleAsync(id);
        if (success)
        {
            this.FlashSuccess("Rol uğurla silindi.");
        }
        else
        {
            this.FlashError(error ?? "Rol silinə bilməz.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Permissions(string id)
    {
        var model = await roleService.GetRolePermissionsAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Permissions(string roleId, List<string> selectedPermissions)
    {
        var (success, error) = await roleService.UpdateRolePermissionsAsync(roleId, selectedPermissions, User);
        if (!success)
        {
            this.FlashError(error ?? "İcazələr yenilənərkən xəta baş verdi.");
            return RedirectToAction(nameof(Permissions), new { id = roleId });
        }

        this.FlashSuccess("Rola aid icazələr uğurla yeniləndi.");
        return RedirectToAction(nameof(Index));
    }
}
