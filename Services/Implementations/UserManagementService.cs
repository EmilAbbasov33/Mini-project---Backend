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

/// <summary>Lists users and changes their role membership, enforcing the anti-escalation rules.</summary>
public class UserManagementService(
    AppDbContext context,
    RoleManager<AppRole> roleManager,
    UserManager<AppUser> userManager) : IUserManagementService
{
    public async Task<IEnumerable<UserManagementViewModel>> GetAllUsersWithRolesAsync()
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

        return users.Select(user => new UserManagementViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            CreatedAt = user.CreatedAt,
            Roles = userRolesDict.GetValueOrDefault(user.Id, new List<string>())
        }).ToList();
    }

    public async Task<ManageUserRolesInputModel?> GetUserRolesForManagementAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var allRoles = await roleManager.Roles.ToListAsync();
        var userRoles = await userManager.GetRolesAsync(user);

        var model = new ManageUserRolesInputModel
        {
            UserId = user.Id,
            UserName = user.UserName ?? user.Email ?? "",
            UserEmail = user.Email ?? "",
            Roles = allRoles.Select(r => new UserRoleSelection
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

        if (userManager.GetUserId(actor) == user.Id)
        {
            return OperationResult.Failure("Öz rollarınızı dəyişə bilməzsiniz.");
        }

        var existingRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var desired = selectedRoles.Where(r => !string.IsNullOrWhiteSpace(r)).ToHashSet();
        if (!desired.IsSubsetOf(existingRoles))
        {
            return OperationResult.Failure("Seçilmiş rollardan biri mövcud deyil.");
        }

        var current = (await userManager.GetRolesAsync(user)).ToHashSet();
        var toRemove = current.Except(desired).ToList();
        var toAdd = desired.Except(current).ToList();

        var touchesSuperAdmin = toRemove.Contains(AppRoles.SuperAdmin) || toAdd.Contains(AppRoles.SuperAdmin);
        if (touchesSuperAdmin && !actor.IsInRole(AppRoles.SuperAdmin))
        {
            return OperationResult.Failure("SuperAdmin rolunu yalnız SuperAdmin təyin edə və ya geri ala bilər.");
        }

        var changedRolePermissions = await context.RoleClaims
            .Where(c => c.ClaimType == AppClaimTypes.Permission)
            .Join(context.Roles, c => c.RoleId, r => r.Id, (c, r) => new { r.Name, c.ClaimValue })
            .Where(x => toAdd.Contains(x.Name!) || toRemove.Contains(x.Name!))
            .Select(x => x.ClaimValue!)
            .ToListAsync();
        if (!actor.CanDelegate(changedRolePermissions))
        {
            return OperationResult.Failure("Sizdə olmayan icazələri daşıyan rolu təyin edə və ya geri ala bilməzsiniz.");
        }

        if (toRemove.Contains(AppRoles.SuperAdmin) &&
            (await userManager.GetUsersInRoleAsync(AppRoles.SuperAdmin)).Count <= 1)
        {
            return OperationResult.Failure("Sistemdə ən azı bir SuperAdmin qalmalıdır.");
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        var result = await userManager.RemoveFromRolesAsync(user, toRemove);
        if (result.Succeeded)
        {
            result = await userManager.AddToRolesAsync(user, toAdd);
        }

        if (!result.Succeeded)
        {
            return result.ToOperationResult();
        }

        // Invalidate existing sessions so the new roles take effect on the user's next request.
        await userManager.UpdateSecurityStampAsync(user);
        await transaction.CommitAsync();
        return OperationResult.Success();
    }
}
