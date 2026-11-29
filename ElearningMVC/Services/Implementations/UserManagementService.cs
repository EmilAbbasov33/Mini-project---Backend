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
    public async Task<AdminUserListVM> GetUserListAsync(string? search, string? status, CancellationToken ct = default)
    {
        // The state comes from restrictions and the Identity lockout, so it is resolved in memory for everybody;
        // the tab counters always describe all users, whatever the search or the selected tab.
        var allUsers = await GetAllUsersWithRolesAsync();
        var normalizedStatus = status is "active" or "frozen" or "banned" ? status : null;

        var users = allUsers.Where(u => normalizedStatus is null || StatusOf(u) == normalizedStatus);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            users = users.Where(u =>
                u.FullName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        var listed = users.ToList();
        var listedIds = listed.Select(u => u.Id).ToList();

        return new AdminUserListVM
        {
            Users = listed,
            EnrollmentCounts = await context.Enrollments
                .Where(e => listedIds.Contains(e.AppUserId))
                .GroupBy(e => e.AppUserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count, ct),
            Search = search,
            Status = normalizedStatus,
            AllCount = allUsers.Count,
            ActiveCount = allUsers.Count(u => StatusOf(u) == "active"),
            FrozenCount = allUsers.Count(u => StatusOf(u) == "frozen"),
            BannedCount = allUsers.Count(u => StatusOf(u) == "banned"),
            NoRoleCount = allUsers.Count(u => u.Roles.Count == 0)
        };
    }

    /// <summary>The status tab a user belongs to; an automatic lockout still counts as active.</summary>
    private static string StatusOf(UserListItemVM user) => user.State switch
    {
        AccountState.Frozen => "frozen",
        AccountState.Banned => "banned",
        _ => "active"
    };

    private async Task<List<UserListItemVM>> GetAllUsersWithRolesAsync()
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

        var now = DateTime.UtcNow;
        var activeByUser = (await context.AccountRestrictions.AsNoTracking().Where(r => r.LiftedAt == null).ToListAsync())
            .Where(r => RestrictionRules.IsActive(r, now))
            .GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(r => r.CreatedAt).First());

        return users.Select(user =>
        {
            var restriction = activeByUser.GetValueOrDefault(user.Id);
            var (state, until) = RestrictionRules.Resolve(restriction, user.LockoutEnd, now);
            return new UserListItemVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                ProfilePictureUrl = user.ProfilePictureUrl,
                CreatedAt = user.CreatedAt,
                Roles = userRolesDict.GetValueOrDefault(user.Id, new List<string>()),
                State = state,
                RestrictedUntil = until,
                RestrictionReason = restriction?.Reason
            };
        }).ToList();
    }

    public async Task<UserDetailsVM?> GetUserDetailsAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var now = DateTime.UtcNow;
        var restrictions = await context.AccountRestrictions
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        var active = restrictions.FirstOrDefault(r => RestrictionRules.IsActive(r, now));
        var (state, until) = RestrictionRules.Resolve(active, user.LockoutEnd, now);
        var last = restrictions.FirstOrDefault();

        var enrollments = await context.Enrollments
            .AsNoTracking()
            .Where(e => e.AppUserId == userId)
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new
            {
                e.CourseId,
                e.Course!.Title,
                Instructors = e.Course.Instructors.OrderBy(i => i.Id).Select(i => i.FullName).ToList(),
                e.EnrolledAt,
                e.Status
            })
            .ToListAsync();

        return new UserDetailsVM
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CreatedAt = user.CreatedAt,
            BirthDate = user.BirthDate,
            Gender = user.Gender,
            Occupation = user.Occupation,
            JobTitle = user.JobTitle,
            Roles = (await userManager.GetRolesAsync(user)).ToList(),
            State = state,
            RestrictedUntil = until,
            LastRestriction = last == null
                ? null
                : new RestrictionHistoryItemVM(
                    last.Type, last.Reason, last.CreatedAt, last.Until, last.CreatedByName, last.LiftedAt, last.LiftedByName, last == active),
            Courses = enrollments
                .Select(e => new ProfileCourseVM(e.CourseId, e.Title, string.Join(", ", e.Instructors), e.EnrolledAt, e.Status))
                .ToList()
        };
    }

    public async Task<RestrictUserPageVM?> GetRestrictionPageAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var now = DateTime.UtcNow;
        var rows = await context.AccountRestrictions
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        var active = rows.FirstOrDefault(r => RestrictionRules.IsActive(r, now));
        var (state, until) = RestrictionRules.Resolve(active, user.LockoutEnd, now);

        return new RestrictUserPageVM
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = (await userManager.GetRolesAsync(user)).ToList(),
            State = state,
            Until = until,
            Reason = active?.Reason,
            Form = new RestrictUserVM { UserId = user.Id },
            History = rows
                .Select(r => new RestrictionHistoryItemVM(
                    r.Type, r.Reason, r.CreatedAt, r.Until, r.CreatedByName, r.LiftedAt, r.LiftedByName, r == active))
                .ToList()
        };
    }

    public async Task<OperationResult> RestrictAsync(RestrictUserVM model, ClaimsPrincipal actor)
    {
        var user = await userManager.FindByIdAsync(model.UserId);
        if (user == null) return OperationResult.NotFound("İstifadəçi tapılmadı.");

        var guard = await ValidateRestrictionAllowedAsync(user, actor);
        if (!guard.Succeeded) return guard;

        // The last active SuperAdmin must stay usable, otherwise nobody could manage the system.
        if (await userManager.IsInRoleAsync(user, nameof(Roles.SuperAdmin)))
        {
            var now0 = DateTime.UtcNow;
            var others = await userManager.GetUsersInRoleAsync(nameof(Roles.SuperAdmin));
            if (!others.Any(u => u.Id != user.Id && (u.LockoutEnd == null || u.LockoutEnd <= now0)))
                return OperationResult.Failure("Sistemdə ən azı bir aktiv SuperAdmin qalmalıdır.");
        }

        var now = DateTime.UtcNow;
        DateTime? until = null;
        if (model.Type == RestrictionType.Freeze)
        {
            until = model.DurationDays > 0
                ? now.AddDays(model.DurationDays)
                : DateTime.SpecifyKind(model.Until!.Value.Date, DateTimeKind.Utc);

            if (until <= now) return OperationResult.Failure("Dondurma tarixi gələcəkdə olmalıdır.");
        }

        var actorName = await GetActorNameAsync(actor);
        await using var transaction = await context.Database.BeginTransactionAsync();

        await CloseActiveRestrictionsAsync(user.Id, actorName, now);
        context.AccountRestrictions.Add(new AccountRestriction
        {
            UserId = user.Id,
            Type = model.Type,
            Reason = model.Reason!.Trim(),
            CreatedAt = now,
            Until = until,
            CreatedByName = actorName
        });
        await context.SaveChangesAsync();

        // Identity refuses sign-in while LockoutEnd is in the future; a ban never runs out.
        var lockoutEnd = until.HasValue ? new DateTimeOffset(until.Value) : DateTimeOffset.MaxValue;
        foreach (var result in new[]
        {
            await userManager.SetLockoutEnabledAsync(user, true),
            await userManager.SetLockoutEndDateAsync(user, lockoutEnd),
            // Ends the user's open sessions within a minute (the cookie is re-validated that often).
            await userManager.UpdateSecurityStampAsync(user)
        })
        {
            if (!result.Succeeded) return result.ToOperationResult();
        }

        await transaction.CommitAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> LiftRestrictionAsync(string userId, ClaimsPrincipal actor)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return OperationResult.NotFound("İstifadəçi tapılmadı.");

        var guard = await ValidateRestrictionAllowedAsync(user, actor);
        if (!guard.Succeeded) return guard;

        var now = DateTime.UtcNow;
        var isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > now;
        var hasActive = await context.AccountRestrictions
            .AnyAsync(r => r.UserId == user.Id && r.LiftedAt == null && (r.Type == RestrictionType.Ban || r.Until > now));
        if (!isLocked && !hasActive) return OperationResult.Failure("Bu hesab hazırda məhdudlaşdırılmayıb.");

        var actorName = await GetActorNameAsync(actor);
        await using var transaction = await context.Database.BeginTransactionAsync();

        await CloseActiveRestrictionsAsync(user.Id, actorName, now);
        await context.SaveChangesAsync();

        foreach (var result in new[]
        {
            await userManager.SetLockoutEndDateAsync(user, null),
            await userManager.ResetAccessFailedCountAsync(user)
        })
        {
            if (!result.Succeeded) return result.ToOperationResult();
        }

        await transaction.CommitAsync();
        return OperationResult.Success();
    }

    public async Task<bool> MayRestrictAsync(string userId, ClaimsPrincipal actor) =>
        await userManager.FindByIdAsync(userId) is not { } target
        || (await ValidateRestrictionAllowedAsync(target, actor)).Succeeded;

    /// <summary>Not yourself, and only a SuperAdmin may change a SuperAdmin's roles (the changed roles are checked on save).</summary>
    public async Task<bool> MayEditRolesAsync(string userId, ClaimsPrincipal actor)
    {
        if (userManager.GetUserId(actor) == userId) return false;
        if (actor.IsInRole(nameof(Roles.SuperAdmin))) return true;

        return await userManager.FindByIdAsync(userId) is not { } target
            || !await userManager.IsInRoleAsync(target, nameof(Roles.SuperAdmin));
    }

    /// <summary>Same anti-escalation rules as role changes: not yourself, SuperAdmin only by SuperAdmin, nobody above your own permissions.</summary>
    private async Task<OperationResult> ValidateRestrictionAllowedAsync(AppUser target, ClaimsPrincipal actor)
    {
        if (userManager.GetUserId(actor) == target.Id)
            return OperationResult.Failure("Öz hesabınızı dondura və ya banlaya bilməzsiniz.");

        if (await userManager.IsInRoleAsync(target, nameof(Roles.SuperAdmin)) && !actor.IsInRole(nameof(Roles.SuperAdmin)))
            return OperationResult.Failure("SuperAdmin hesabını yalnız SuperAdmin dondura, banlaya və ya aça bilər.");

        var targetPermissions = await context.UserRoles
            .Where(ur => ur.UserId == target.Id)
            .Join(context.RoleClaims.Where(c => c.ClaimType == AppClaimTypes.Permission),
                ur => ur.RoleId, c => c.RoleId, (ur, c) => c.ClaimValue!)
            .Distinct()
            .ToListAsync();
        if (!actor.CanDelegate(targetPermissions))
            return OperationResult.Failure("Sizdə olmayan icazələri daşıyan istifadəçinin hesabına toxuna bilməzsiniz.");

        return OperationResult.Success();
    }

    /// <summary>Marks the restrictions that are still in force as lifted (expired freezes are left as they are).</summary>
    private async Task CloseActiveRestrictionsAsync(string userId, string actorName, DateTime now)
    {
        var open = await context.AccountRestrictions.Where(r => r.UserId == userId && r.LiftedAt == null).ToListAsync();
        foreach (var restriction in open.Where(r => RestrictionRules.IsActive(r, now)))
        {
            restriction.LiftedAt = now;
            restriction.LiftedByName = actorName;
        }
    }

    private async Task<string> GetActorNameAsync(ClaimsPrincipal actor)
    {
        var user = await userManager.GetUserAsync(actor);
        var name = !string.IsNullOrWhiteSpace(user?.FullName) ? user.FullName : user?.Email ?? actor.Identity?.Name;
        return string.IsNullOrWhiteSpace(name) ? "Admin" : name;
    }

    public async Task<ManageUserRolesVM?> GetUserRolesForManagementAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var allRoles = await roleManager.Roles.ToListAsync();
        var userRoles = await userManager.GetRolesAsync(user);

        return new ManageUserRolesVM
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
