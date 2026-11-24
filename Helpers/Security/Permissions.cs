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
    }

    public static class Settings
    {
        public const string Manage = "Permissions.Settings.Manage";
    }

    public static class Content
    {
        public const string Manage = "Permissions.Content.Manage";
    }

    public static List<string> GetAllPermissions()
    {
        return
        [
            Courses.View,
            Courses.Create,
            Courses.Edit,
            Courses.Delete,
            Categories.Manage,
            Instructors.Manage,
            Testimonials.Manage,
            Messages.Manage,
            Enrollments.View,
            Roles.Manage,
            Users.Manage,
            Settings.Manage,
            Content.Manage
        ];
    }

    public static Dictionary<string, List<string>> GetGroupedPermissions()
    {
        return new Dictionary<string, List<string>>
        {
            ["Kurslar"] = [Courses.View, Courses.Create, Courses.Edit, Courses.Delete],
            ["Kateqoriyalar"] = [Categories.Manage],
            ["Təlimçilər"] = [Instructors.Manage],
            ["Rəylər"] = [Testimonials.Manage],
            ["Müraciətlər"] = [Messages.Manage],
            ["Qeydiyyatlar"] = [Enrollments.View],
            ["Rollar"] = [Roles.Manage],
            ["İstifadəçilər"] = [Users.Manage],
            ["Sayt ayarları"] = [Settings.Manage],
            ["Ana səhifə məzmunu"] = [Content.Manage]
        };
    }
}
