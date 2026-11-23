using System.Security.Claims;
using ElearningMvc.Common;
using ElearningMvc.Data;
using ElearningMvc.Extensions;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;
using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

public class RoleService(
    AppDbContext context,
    RoleManager<AppRole> roleManager,
    UserManager<AppUser> userManager) : IRoleService
{
    public async Task<IEnumerable<RoleViewModel>> GetAllRolesAsync()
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

        return roles.Select(role => new RoleViewModel
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            UsersCount = userCounts.GetValueOrDefault(role.Id, 0),
            PermissionsCount = claimCounts.GetValueOrDefault(role.Id, 0)
        }).ToList();
    }

    public async Task<RoleViewModel?> GetRoleByIdAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return null;

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
        var claims = await roleManager.GetClaimsAsync(role);

        return new RoleViewModel
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            UsersCount = usersInRole.Count,
            PermissionsCount = claims.Count(c => c.Type == AppClaimTypes.Permission)
        };
    }

    public async Task<OperationResult> CreateRoleAsync(RoleInputModel model)
    {
        if (await roleManager.RoleExistsAsync(model.Name))
        {
            return OperationResult.Failure("Bu adda rol artıq mövcuddur.");
        }

        var result = await roleManager.CreateAsync(new AppRole(model.Name, model.Description));
        return result.ToOperationResult();
    }

    public async Task<OperationResult> UpdateRoleAsync(RoleInputModel model)
    {
        var role = await roleManager.FindByIdAsync(model.Id!);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        if (AppRoles.Protected.Contains(role.Name!) && model.Name != role.Name)
        {
            return OperationResult.Failure($"{role.Name} sistem rolunun adı dəyişdirilə bilməz.");
        }

        role.Name = model.Name;
        role.Description = model.Description;

        var result = await roleManager.UpdateAsync(role);
        return result.ToOperationResult();
    }

    public async Task<OperationResult> DeleteRoleAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        if (AppRoles.Protected.Contains(role.Name!))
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

    public async Task<ManagePermissionsViewModel?> GetRolePermissionsAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return null;

        var existingClaims = await roleManager.GetClaimsAsync(role);
        var existingClaimValues = existingClaims.Where(c => c.Type == AppClaimTypes.Permission).Select(c => c.Value).ToHashSet();

        var groupedDict = Permissions.GetGroupedPermissions();
        var resultGrouped = new Dictionary<string, List<PermissionSelection>>();

        foreach (var (groupName, permissionValues) in groupedDict)
        {
            var list = new List<PermissionSelection>();
            foreach (var perm in permissionValues)
            {
                list.Add(new PermissionSelection
                {
                    PermissionValue = perm,
                    DisplayName = perm.Replace("Permissions.", "").Replace(".", " - "),
                    IsSelected = existingClaimValues.Contains(perm)
                });
            }
            resultGrouped[groupName] = list;
        }

        return new ManagePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name!,
            GroupedPermissions = resultGrouped
        };
    }

    public async Task<OperationResult> UpdateRolePermissionsAsync(
        string roleId, IReadOnlyCollection<string> selectedPermissions, ClaimsPrincipal actor)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null) return OperationResult.NotFound("Rol tapılmadı.");

        if (role.Name == AppRoles.SuperAdmin)
        {
            return OperationResult.Failure("SuperAdmin rolu bütün icazələrə avtomatik malikdir və dəyişdirilə bilməz.");
        }

        if (!actor.IsInRole(AppRoles.SuperAdmin) && actor.IsInRole(role.Name!))
        {
            return OperationResult.Failure("Özünüzün aid olduğunuz rolun icazələrini dəyişə bilməzsiniz.");
        }

        var knownPermissions = Permissions.GetAllPermissions().ToHashSet();
        var desired = selectedPermissions.Where(knownPermissions.Contains).ToHashSet();

        var current = (await roleManager.GetClaimsAsync(role))
            .Where(c => c.Type == AppClaimTypes.Permission)
            .ToList();

        var changed = desired.ToHashSet();
        changed.SymmetricExceptWith(current.Select(c => c.Value));
        if (!actor.CanDelegate(changed))
        {
            return OperationResult.Failure("Yalnız özünüzə məxsus icazələri verə və ya geri ala bilərsiniz.");
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        foreach (var claim in current.Where(c => !desired.Contains(c.Value)))
        {
            await roleManager.RemoveClaimAsync(role, claim);
        }

        var currentValues = current.Select(c => c.Value).ToHashSet();
        foreach (var permission in desired.Where(p => !currentValues.Contains(p)))
        {
            await roleManager.AddClaimAsync(role, new Claim(AppClaimTypes.Permission, permission));
        }

        // Force members of this role to pick up the new permissions on their next request.
        foreach (var user in await userManager.GetUsersInRoleAsync(role.Name!))
        {
            await userManager.UpdateSecurityStampAsync(user);
        }

        await transaction.CommitAsync();
        return OperationResult.Success();
    }
}
