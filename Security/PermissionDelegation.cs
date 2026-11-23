using System.Security.Claims;

namespace ElearningMvc.Security;

public static class PermissionDelegation
{
    /// <summary>
    /// A non-SuperAdmin may only hand out (or take away) permissions they hold themselves,
    /// otherwise they could escalate through a second account or a role they don't belong to.
    /// </summary>
    public static bool CanDelegate(this ClaimsPrincipal actor, IEnumerable<string> permissions) =>
        actor.IsInRole(AppRoles.SuperAdmin) ||
        permissions.All(p => actor.HasClaim(AppClaimTypes.Permission, p));
}
