using Microsoft.AspNetCore.Authorization;

namespace ElearningMvc.Helpers.Security;

/// <summary>
/// Satisfied when the user is a SuperAdmin, or holds the given permission claim.
/// A <c>null</c> permission means "any permission at all" (used for entering the admin area).
/// </summary>
public sealed class PermissionRequirement(string? permission) : IAuthorizationRequirement
{
    public string? Permission { get; } = permission;
}
