using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Manage)]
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
        return View(new RoleVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(RoleVM model) =>
        this.SaveAsync(model, () => roleService.CreateRoleAsync(model), "Rol uğurla yaradıldı.");

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await roleService.GetRoleByIdAsync(id);
        if (role == null) return NotFound();

        var model = new RoleVM
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(RoleVM model) =>
        this.SaveAsync(model, () => roleService.UpdateRoleAsync(model), "Rol uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(string id) =>
        this.DeleteAsync(() => roleService.DeleteRoleAsync(id), "Rol uğurla silindi.");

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
