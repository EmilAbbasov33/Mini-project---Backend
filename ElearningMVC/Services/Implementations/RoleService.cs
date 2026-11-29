using System.Security.Claims;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class RoleService(
    AppDbContext context,
    RoleManager<AppRole> roleManager,
    UserManager<AppUser> userManager) : IRoleService
{
    public async Task<IReadOnlyList<RoleListItemVM>> GetAllRolesAsync()
    {
        var roles = await roleManager.Roles.AsNoTracking().ToListAsync();

        // Optimized single-query aggregations instead of N+1 roundtrips
        var userCounts = await context.UserRoles
            .GroupBy(ur => ur.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count);

        var claimCounts = await context.RoleClaims
            .Where(c => c.ClaimType == AppClaimTypes.Permission)
            .GroupBy(c => c.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count);

        return roles.Select(role => new RoleListItemVM
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            UsersCount = userCounts.GetValueOrDefault(role.Id, 0),
            PermissionsCount = claimCounts.GetValueOrDefault(role.Id, 0)
        }).ToList();
    }

    public async Task<RoleListItemVM?> GetRoleByIdAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return null;

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
        var claims = await roleManager.GetClaimsAsync(role);

        return new RoleListItemVM
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            UsersCount = usersInRole.Count,
            PermissionsCount = claims.Count(c => c.Type == AppClaimTypes.Permission)
        };
    }

    public async Task<OperationResult> CreateRoleAsync(RoleVM model)
    {
        if (await roleManager.RoleExistsAsync(model.Name))
        {
            return OperationResult.Failure("Bu adda rol artıq mövcuddur.");
        }

        var result = await roleManager.CreateAsync(new AppRole(model.Name, model.Description));
        return result.ToOperationResult();
    }

    public async Task<OperationResult> UpdateRoleAsync(RoleVM model, ClaimsPrincipal actor)
    {
        var role = await roleManager.FindByIdAsync(model.Id!);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        if (!actor.CanEditRole(role.Name))
            return OperationResult.Failure("Bu rolu dəyişdirmək üçün icazəniz yoxdur.");

        if (role.Name.IsProtectedRole() && model.Name != role.Name)
        {
            return OperationResult.Failure($"{role.Name} sistem rolunun adı dəyişdirilə bilməz.");
        }

        role.Name = model.Name;
        role.Description = model.Description;

        var result = await roleManager.UpdateAsync(role);
        return result.ToOperationResult();
    }

    public async Task<OperationResult> DeleteRoleAsync(string roleId, ClaimsPrincipal actor)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        if (!actor.CanEditRole(role.Name))
            return OperationResult.Failure("Bu rolu silmək üçün icazəniz yoxdur.");

        var rolePermissions = (await roleManager.GetClaimsAsync(role))
            .Where(c => c.Type == AppClaimTypes.Permission)
            .Select(c => c.Value);
        if (!actor.CanDelegate(rolePermissions))
            return OperationResult.Failure("Özünüzdə olmayan icazələri daşıyan rolu silə bilməzsiniz.");

        if (role.Name.IsProtectedRole())
        {
            return OperationResult.Failure($"{role.Name} sistemi təmin edən əsas roldur və silinə bilməz.");
        }

        var users = await userManager.GetUsersInRoleAsync(role.Name!);
        if (users.Any())
        {
            return OperationResult.Failure("Bu rola təyin edilmiş istifadəçilər var. Əvvəlcə istifadəçilərin rolunu dəyişin.");
        }

        var result = await roleManager.DeleteAsync(role);
        return result.ToOperationResult();
    }

    public async Task<ManagePermissionsVM?> GetRolePermissionsAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return null;

        var existingClaims = await roleManager.GetClaimsAsync(role);
        var existingClaimValues = existingClaims.Where(c => c.Type == AppClaimTypes.Permission).Select(c => c.Value).ToHashSet();

        return new ManagePermissionsVM
        {
            RoleId = role.Id,
            RoleName = role.Name!,
            GroupedPermissions = Permissions.GetGroupedPermissions().ToDictionary(
                group => group.Key,
                group => group.Value.Select(perm => new PermissionSelectionVM
                {
                    PermissionValue = perm,
                    DisplayName = perm.Replace("Permissions.", "").Replace(".", " - "),
                    IsSelected = existingClaimValues.Contains(perm)
                }).ToList())
        };
    }

    public async Task<OperationResult> UpdateRolePermissionsAsync(
        string roleId, IReadOnlyCollection<string> selectedPermissions, ClaimsPrincipal actor)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        var knownPermissions = Permissions.GetAllPermissions().ToHashSet();
        var desired = Permissions.WithRequiredView(selectedPermissions.Where(knownPermissions.Contains));
        var current = (await roleManager.GetClaimsAsync(role))
            .Where(c => c.Type == AppClaimTypes.Permission)
            .ToList();

        var validation = ValidatePermissionUpdate(role, desired, current, actor);
        if (!validation.Succeeded) return validation;

        return await ApplyPermissionUpdateAsync(role, desired, current);
    }

    private static OperationResult ValidatePermissionUpdate(
        AppRole role, HashSet<string> desired, List<Claim> current, ClaimsPrincipal actor)
    {
        if (role.Name == nameof(Roles.SuperAdmin))
            return OperationResult.Failure("SuperAdmin rolu bütün icazələrə avtomatik malikdir və dəyişdirilə bilməz.");

        if (!actor.IsInRole(nameof(Roles.SuperAdmin)) && actor.IsInRole(role.Name!))
            return OperationResult.Failure("Özünüzün aid olduğunuz rolun icazələrini dəyişə bilməzsiniz.");

        var changed = desired.ToHashSet();
        changed.SymmetricExceptWith(current.Select(c => c.Value));
        if (!actor.CanDelegate(changed))
            return OperationResult.Failure("Yalnız özünüzə məxsus icazələri verə və ya geri ala bilərsiniz.");

        return OperationResult.Success();
    }

    private async Task<OperationResult> ApplyPermissionUpdateAsync(
        AppRole role, HashSet<string> desired, List<Claim> current)
    {
        // Any failed step returns before the commit, so the transaction rolls back and nothing is half-saved.
        await using var transaction = await context.Database.BeginTransactionAsync();

        foreach (var claim in current.Where(c => !desired.Contains(c.Value)))
        {
            var removed = await roleManager.RemoveClaimAsync(role, claim);
            if (!removed.Succeeded) return removed.ToOperationResult();
        }

        var currentValues = current.Select(c => c.Value).ToHashSet();
        foreach (var permission in desired.Where(p => !currentValues.Contains(p)))
        {
            var added = await roleManager.AddClaimAsync(role, new Claim(AppClaimTypes.Permission, permission));
            if (!added.Succeeded) return added.ToOperationResult();
        }

        // Force members of this role to pick up the new permissions on their next request.
        foreach (var user in await userManager.GetUsersInRoleAsync(role.Name!))
        {
            var stamped = await userManager.UpdateSecurityStampAsync(user);
            if (!stamped.Succeeded) return stamped.ToOperationResult();
        }

        await transaction.CommitAsync();
        return OperationResult.Success();
    }
}
