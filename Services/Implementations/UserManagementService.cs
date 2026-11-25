using System.Security.Claims;
using ElearningMvc.Data;
using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Services.Implementations;

/// <summary>Lists users and changes their role membership, enforcing the anti-escalation rules.</summary>
public class UserManagementService(
    AppDbContext context,
    RoleManager<AppRole> roleManager,
    UserManager<AppUser> userManager) : IUserManagementService
{
    public async Task<IEnumerable<UserListItemVM>> GetAllUsersWithRolesAsync()
    {
        var users = await userManager.Users.AsNoTracking().ToListAsync();

        // Optimized batch query joining UserRoles with Roles
        var userRolesLookup = await (from ur in context.UserRoles
                                     join r in context.Roles on ur.RoleId equals r.Id
                                     select new { ur.UserId, RoleName = r.Name })
                                     .ToListAsync();

        var userRolesDict = userRolesLookup
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => (IList<string>)g.Select(x => x.RoleName!).ToList());

        return users.Select(user => new UserListItemVM
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            CreatedAt = user.CreatedAt,
            Roles = userRolesDict.GetValueOrDefault(user.Id, new List<string>())
        }).ToList();
    }

    public async Task<ManageUserRolesVM?> GetUserRolesForManagementAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var allRoles = await roleManager.Roles.ToListAsync();
        var userRoles = await userManager.GetRolesAsync(user);

        var model = new ManageUserRolesVM
        {
            UserId = user.Id,
            UserName = user.UserName ?? user.Email ?? "",
            UserEmail = user.Email ?? "",
            Roles = allRoles.Select(r => new UserRoleSelectionVM
            {
                RoleName = r.Name!,
                IsSelected = userRoles.Contains(r.Name!)
            }).ToList()
        };

        return model;
    }

    public async Task<OperationResult> UpdateUserRolesAsync(
        string userId, IReadOnlyCollection<string> selectedRoles, ClaimsPrincipal actor)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return OperationResult.NotFound("İstifadəçi tapılmadı.");

        var desired = selectedRoles.Where(r => !string.IsNullOrWhiteSpace(r)).ToHashSet();
        var current = (await userManager.GetRolesAsync(user)).ToHashSet();
        var toRemove = current.Except(desired).ToList();
        var toAdd = desired.Except(current).ToList();

        var validation = await ValidateRoleUpdateAsync(user, desired, toRemove, toAdd, actor);
        if (!validation.Succeeded) return validation;

        return await ApplyRoleUpdateAsync(user, toRemove, toAdd);
    }

    private async Task<OperationResult> ValidateRoleUpdateAsync(
        AppUser user, HashSet<string> desired, List<string> toRemove, List<string> toAdd, ClaimsPrincipal actor)
    {
        if (userManager.GetUserId(actor) == user.Id)
            return OperationResult.Failure("Öz rollarınızı dəyişə bilməzsiniz.");

        var existingRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync();
        if (!desired.IsSubsetOf(existingRoles))
            return OperationResult.Failure("Seçilmiş rollardan biri mövcud deyil.");

        var touchesSuperAdmin = toRemove.Contains(nameof(Roles.SuperAdmin)) || toAdd.Contains(nameof(Roles.SuperAdmin));
        if (touchesSuperAdmin && !actor.IsInRole(nameof(Roles.SuperAdmin)))
            return OperationResult.Failure("SuperAdmin rolunu yalnız SuperAdmin təyin edə və ya geri ala bilər.");

        var changedRolePermissions = await context.RoleClaims
            .Where(c => c.ClaimType == AppClaimTypes.Permission)
            .Join(context.Roles, c => c.RoleId, r => r.Id, (c, r) => new { r.Name, c.ClaimValue })
            .Where(x => toAdd.Contains(x.Name!) || toRemove.Contains(x.Name!))
            .Select(x => x.ClaimValue!)
            .ToListAsync();
        if (!actor.CanDelegate(changedRolePermissions))
            return OperationResult.Failure("Sizdə olmayan icazələri daşıyan rolu təyin edə və ya geri ala bilməzsiniz.");

        if (toRemove.Contains(nameof(Roles.SuperAdmin)) &&
            (await userManager.GetUsersInRoleAsync(nameof(Roles.SuperAdmin))).Count <= 1)
            return OperationResult.Failure("Sistemdə ən azı bir SuperAdmin qalmalıdır.");

        return OperationResult.Success();
    }

    private async Task<OperationResult> ApplyRoleUpdateAsync(AppUser user, List<string> toRemove, List<string> toAdd)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var result = await userManager.RemoveFromRolesAsync(user, toRemove);
        if (result.Succeeded)
        {
            result = await userManager.AddToRolesAsync(user, toAdd);
        }

        if (!result.Succeeded) return result.ToOperationResult();

        // Invalidate existing sessions so the new roles take effect on the user's next request.
        await userManager.UpdateSecurityStampAsync(user);
        await transaction.CommitAsync();
        return OperationResult.Success();
    }
}
