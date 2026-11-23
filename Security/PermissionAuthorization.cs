using Microsoft.AspNetCore.Authorization;

namespace ElearningMvc.Security;

/// <summary>
/// Satisfied when the user is a SuperAdmin, or holds the given permission claim.
/// A <c>null</c> permission means "any permission at all" (used for entering the admin area).
/// </summary>
public sealed class PermissionRequirement(string? permission) : IAuthorizationRequirement
{
    public string? Permission { get; } = permission;
}

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var user = context.User;
        var allowed = user.IsInRole(AppRoles.SuperAdmin) ||
                      (requirement.Permission == null
                          ? user.HasClaim(c => c.Type == AppClaimTypes.Permission)
                          : user.HasClaim(AppClaimTypes.Permission, requirement.Permission));

        if (allowed)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
