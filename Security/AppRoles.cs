namespace ElearningMvc.Security;

/// <summary>Names of the built-in roles the system depends on.</summary>
public static class AppRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Instructor = "Instructor";
    public const string Member = "Member";

    /// <summary>Roles that must always exist and therefore cannot be deleted.</summary>
    public static readonly IReadOnlySet<string> Protected = new HashSet<string> { SuperAdmin, Member };
}

/// <summary>Custom claim types used by the application.</summary>
public static class AppClaimTypes
{
    public const string Permission = "Permission";
}
