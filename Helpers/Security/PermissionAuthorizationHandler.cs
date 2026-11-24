using Microsoft.AspNetCore.Authorization;

namespace ElearningMvc.Helpers.Security;

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var user = context.User;
        var allowed = user.IsInRole(nameof(Roles.SuperAdmin)) ||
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
