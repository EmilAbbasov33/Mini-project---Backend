namespace ElearningMvc.Helpers.Security;

public static class Permissions
{
    /// <summary>Policy name for entering the admin area (not a grantable permission).</summary>
    public const string AdminPanel = "AdminPanel";

    public static class Courses
    {
        public const string View = "Permissions.Courses.View";
        public const string Create = "Permissions.Courses.Create";
        public const string Edit = "Permissions.Courses.Edit";
        public const string Delete = "Permissions.Courses.Delete";
    }

    public static class Categories
    {
        public const string Manage = "Permissions.Categories.Manage";
    }

    public static class Instructors
    {
        public const string Manage = "Permissions.Instructors.Manage";
    }

    public static class Testimonials
    {
        public const string Manage = "Permissions.Testimonials.Manage";
    }

    public static class Messages
    {
        public const string Manage = "Permissions.Messages.Manage";
    }

    public static class Reviews
    {
        public const string Manage = "Permissions.Reviews.Manage";
    }

    public static class Enrollments
    {
        public const string View = "Permissions.Enrollments.View";
    }

    public static class Roles
    {
        public const string Manage = "Permissions.Roles.Manage";
    }

    public static class Users
    {
        public const string Manage = "Permissions.Users.Manage";

        /// <summary>Freeze, ban and re-activate accounts.</summary>
        public const string Restrict = "Permissions.Users.Restrict";
    }

    public static class Settings
    {
        public const string Manage = "Permissions.Settings.Manage";
    }

    public static class Content
    {
        public const string Manage = "Permissions.Content.Manage";
    }

    /// <summary>Every grantable permission, derived from <see cref="GetGroupedPermissions"/> so the two cannot drift apart.</summary>
    public static List<string> GetAllPermissions() => GetGroupedPermissions().Values.SelectMany(p => p).ToList();

    public static Dictionary<string, List<string>> GetGroupedPermissions() =>
        new()
        {
            ["Kurslar"] = [Courses.View, Courses.Create, Courses.Edit, Courses.Delete],
            ["Kateqoriyalar"] = [Categories.Manage],
            ["Təlimçilər"] = [Instructors.Manage],
            ["Rəylər"] = [Testimonials.Manage],
            ["Müraciətlər"] = [Messages.Manage],
            ["Kurs rəyləri"] = [Reviews.Manage],
            ["Qeydiyyatlar"] = [Enrollments.View],
            ["Rollar"] = [Roles.Manage],
            ["İstifadəçilər"] = [Users.Manage, Users.Restrict],
            ["Sayt ayarları"] = [Settings.Manage],
            ["Ana səhifə məzmunu"] = [Content.Manage]
        };
}
