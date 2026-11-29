using System.Security.Claims;

namespace ElearningMvc.Helpers.Security;

public static class PermissionDelegation
{
    /// <summary>
    /// A non-SuperAdmin may only hand out (or take away) permissions they hold themselves,
    /// otherwise they could escalate through a second account or a role they don't belong to.
    /// </summary>
    public static bool CanDelegate(this ClaimsPrincipal actor, IEnumerable<string> permissions) =>
        actor.IsInRole(nameof(Roles.SuperAdmin)) ||
        permissions.All(p => actor.HasClaim(AppClaimTypes.Permission, p));

    /// <summary>Only SuperAdmin may touch SuperAdmin; nobody else may edit or delete a role they belong to.</summary>
    public static bool CanEditRole(this ClaimsPrincipal actor, string? roleName) =>
        actor.IsInRole(nameof(Roles.SuperAdmin)) ||
        (roleName != nameof(Roles.SuperAdmin) && !actor.IsInRole(roleName ?? string.Empty));
}
