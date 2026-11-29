using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.View)]
public class RolesController(IRoleService roleService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? id = null)
    {
        var roles = (await roleService.GetAllRolesAsync()).ToList();
        var selected = !string.IsNullOrEmpty(id)
            ? roles.FirstOrDefault(r => r.Id == id) ?? roles.FirstOrDefault()
            : roles.FirstOrDefault();

        var perms = selected is not null
            ? await roleService.GetRolePermissionsAsync(selected.Id)
            : null;

        var totalPermissions = Helpers.Security.Permissions.GetAllPermissions().Count;
        var selectedPermCount = perms?.GroupedPermissions.Values
            .SelectMany(x => x)
            .Count(x => x.IsSelected) ?? 0;

        var vm = new AdminRolesPageVM
        {
            Roles = roles,
            SelectedRole = selected,
            SelectedPermissions = perms,
            TotalPermissionsCount = totalPermissions
        };

        var roleSummary = selected is null
            ? "Rol seçin."
            : selected.Name == nameof(Roles.SuperAdmin)
                ? "SuperAdmin bütün qapıları açır."
                : $"{selected.Name} {selectedPermCount} / {totalPermissions} icazəyə malikdir.";

        this.SetAside(new AsideCardVM(
            Image: "roles.webp",
            Title: "Açar dəstəsi",
            Summary: roleSummary,
            Stats:
            [
                new("Rol", roles.Count.ToString()),
                new("İstifadəçi", (selected?.UsersCount ?? 0).ToString())
            ],
            SceneName: "Roles",
            SceneData: new VitrinSceneDataVM
            {
                GrantedPermissions = selectedPermCount,
                TotalPermissions = totalPermissions
            }));

        return View(vm);
    }

    [HttpGet]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Create)]
    public IActionResult Create()
    {
        return View(new RoleVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Create)]
    public Task<IActionResult> Create(RoleVM model) =>
        this.SaveAsync(model, () => roleService.CreateRoleAsync(model), "Rol uğurla yaradıldı.");

    [HttpGet]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Edit)]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await roleService.GetRoleByIdAsync(id);
        if (role is null) return NotFound();
        if (!User.CanEditRole(role.Name)) return Forbid();

        return View(new RoleVM { Id = role.Id, Name = role.Name, Description = role.Description });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Edit)]
    public Task<IActionResult> Edit(RoleVM model) =>
        this.SaveAsync(model, () => roleService.UpdateRoleAsync(model, User), "Rol uğurla yeniləndi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Delete)]
    public Task<IActionResult> Delete(string id) =>
        this.DeleteAsync(() => roleService.DeleteRoleAsync(id, User), "Rol uğurla silindi.");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = ElearningMvc.Helpers.Security.Permissions.Roles.Edit)]
    public async Task<IActionResult> Permissions(string roleId, List<string> selectedPermissions)
    {
        var (success, error) = await roleService.UpdateRolePermissionsAsync(roleId, selectedPermissions, User);
        if (!success)
        {
            this.FlashError(error ?? "İcazələr yenilənərkən xəta baş verdi.");
        }
        else
        {
            this.FlashSuccess("Rola aid icazələr uğurla yeniləndi.");
        }

        return RedirectToAction(nameof(Index), new { id = roleId });
    }
}
