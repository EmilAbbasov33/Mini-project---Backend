using System.Security.Claims;

namespace ElearningMvc.Services.Interfaces;

public interface IUserManagementService
{
    /// <summary>The admin user table: search, status tab and the counters (roles and actor flags are added by the caller).</summary>
    Task<AdminUserListVM> GetUserListAsync(string? search, string? status, CancellationToken ct = default);

    Task<UserDetailsVM?> GetUserDetailsAsync(string userId);
    Task<ManageUserRolesVM?> GetUserRolesForManagementAsync(string userId);
    Task<OperationResult> UpdateUserRolesAsync(string userId, IReadOnlyCollection<string> selectedRoles, ClaimsPrincipal actor);

    Task<RestrictUserPageVM?> GetRestrictionPageAsync(string userId);
    Task<OperationResult> RestrictAsync(RestrictUserVM model, ClaimsPrincipal actor);
    Task<OperationResult> LiftRestrictionAsync(string userId, ClaimsPrincipal actor);

    // The checks the POST actions run, for the pages and buttons in front of them.
    // A missing user returns true, so the page itself answers "not found".
    Task<bool> MayRestrictAsync(string userId, ClaimsPrincipal actor);
    Task<bool> MayEditRolesAsync(string userId, ClaimsPrincipal actor);
}
