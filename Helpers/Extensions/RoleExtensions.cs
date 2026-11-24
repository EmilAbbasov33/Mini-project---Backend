namespace ElearningMvc.Helpers.Extensions;

public static class RoleExtensions
{
    /// <summary>SuperAdmin and Member must always exist, so they cannot be renamed or deleted.</summary>
    public static bool IsProtectedRole(this string? roleName) =>
        roleName is nameof(Roles.SuperAdmin) or nameof(Roles.Member);
}
