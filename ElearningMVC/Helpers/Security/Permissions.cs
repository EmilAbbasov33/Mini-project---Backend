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
        public const string View = "Permissions.Categories.View";
        public const string Create = "Permissions.Categories.Create";
        public const string Edit = "Permissions.Categories.Edit";
        public const string Delete = "Permissions.Categories.Delete";
    }

    public static class Instructors
    {
        public const string View = "Permissions.Instructors.View";
        public const string Create = "Permissions.Instructors.Create";
        public const string Edit = "Permissions.Instructors.Edit";
        public const string Delete = "Permissions.Instructors.Delete";
    }

    /// <summary>The home page content: the slider and the feature cards.</summary>
    public static class Content
    {
        public const string View = "Permissions.Content.View";
        public const string Edit = "Permissions.Content.Edit";
    }

    /// <summary>The student testimonials shown on the home page.</summary>
    public static class Testimonials
    {
        public const string View = "Permissions.Testimonials.View";
        public const string Create = "Permissions.Testimonials.Create";
        public const string Edit = "Permissions.Testimonials.Edit";
        public const string Delete = "Permissions.Testimonials.Delete";
    }

    public static class Settings
    {
        public const string View = "Permissions.Settings.View";
        public const string Edit = "Permissions.Settings.Edit";
    }

    public static class Enrollments
    {
        public const string View = "Permissions.Enrollments.View";
        public const string Edit = "Permissions.Enrollments.Edit";
    }

    /// <summary>The reviews students write on course pages.</summary>
    public static class Reviews
    {
        public const string View = "Permissions.Reviews.View";
        public const string Approve = "Permissions.Reviews.Approve";
        public const string Delete = "Permissions.Reviews.Delete";
    }

    public static class Messages
    {
        public const string View = "Permissions.Messages.View";
        public const string Delete = "Permissions.Messages.Delete";
    }

    public static class Users
    {
        public const string View = "Permissions.Users.View";

        /// <summary>Change which roles a user has.</summary>
        public const string Edit = "Permissions.Users.Edit";

        /// <summary>Freeze, ban and re-activate accounts.</summary>
        public const string Restrict = "Permissions.Users.Restrict";
    }

    public static class Roles
    {
        public const string View = "Permissions.Roles.View";
        public const string Create = "Permissions.Roles.Create";
        public const string Edit = "Permissions.Roles.Edit";
        public const string Delete = "Permissions.Roles.Delete";
    }

    /// <summary>One row of the permission table: a part of the admin panel and the actions that exist for it.</summary>
    public sealed record Section(
        string Label,
        string Hint,
        string View,
        string? Create = null,
        string? Edit = null,
        string? Delete = null,
        string? Special = null,
        string? SpecialLabel = null)
    {
        public IEnumerable<string> All => new[] { View, Create, Edit, Delete, Special }.OfType<string>();
    }

    public sealed record SectionGroup(string Title, IReadOnlyList<Section> Sections);

    /// <summary>The single description of every grantable permission; the role page, the policies and the checks all derive from it.</summary>
    public static IReadOnlyList<SectionGroup> Layout { get; } =
    [
        new("Kataloq",
        [
            new("Kurslar", "Kurs siyahısı və məzmunu", Courses.View, Courses.Create, Courses.Edit, Courses.Delete),
            new("Kateqoriyalar", "Kursların qruplaşdırılması", Categories.View, Categories.Create, Categories.Edit, Categories.Delete),
            new("Təlimçilər", "Təlimçi profilləri", Instructors.View, Instructors.Create, Instructors.Edit, Instructors.Delete)
        ]),
        new("Sayt məzmunu",
        [
            new("Ana səhifə məzmunu", "Slayder və üstünlüklər", Content.View, Edit: Content.Edit),
            new("Rəylər (ana səhifə)", "Saytda göstərilən tələbə rəyləri", Testimonials.View, Testimonials.Create, Testimonials.Edit, Testimonials.Delete),
            new("Sayt ayarları", "Əlaqə, sosial şəbəkə, ümumi ayarlar", Settings.View, Edit: Settings.Edit)
        ]),
        new("Tələbələr",
        [
            new("Qeydiyyatlar", "Kursa yazılmalar və statusu", Enrollments.View, Edit: Enrollments.Edit),
            new("Kurs rəyləri", "Kurs səhifələrindəki rəylər", Reviews.View, Delete: Reviews.Delete, Special: Reviews.Approve, SpecialLabel: "Təsdiq"),
            new("Müraciətlər", "Əlaqə və profil müraciətləri", Messages.View, Delete: Messages.Delete)
        ]),
        new("İdarəetmə",
        [
            new("İstifadəçilər", "Hesablar və rolların təyini", Users.View, Edit: Users.Edit, Special: Users.Restrict, SpecialLabel: "Dondur / banla"),
            new("Rollar", "Rollar və icazələr", Roles.View, Roles.Create, Roles.Edit, Roles.Delete)
        ])
    ];

    /// <summary>Every grantable permission.</summary>
    public static List<string> GetAllPermissions() => Layout.SelectMany(g => g.Sections).SelectMany(s => s.All).ToList();

    public static Dictionary<string, List<string>> GetGroupedPermissions() =>
        Layout.ToDictionary(g => g.Title, g => g.Sections.SelectMany(s => s.All).ToList());

    /// <summary>Adds "view" to every section where something else is granted, because the rest only makes sense with it.</summary>
    public static HashSet<string> WithRequiredView(IEnumerable<string> selected)
    {
        var result = selected.ToHashSet();
        foreach (var section in Layout.SelectMany(g => g.Sections))
        {
            if (section.All.Any(result.Contains))
            {
                result.Add(section.View);
            }
        }

        return result;
    }

    /// <summary>
    /// The single "Manage" permissions that existed before the actions were split, and what each one stands for now.
    /// Used once to carry existing roles over without taking anything away from them.
    /// </summary>
    public static IReadOnlyDictionary<string, string[]> Legacy { get; } = new Dictionary<string, string[]>
    {
        ["Permissions.Categories.Manage"] = [Categories.View, Categories.Create, Categories.Edit, Categories.Delete],
        ["Permissions.Instructors.Manage"] = [Instructors.View, Instructors.Create, Instructors.Edit, Instructors.Delete],
        ["Permissions.Testimonials.Manage"] = [Testimonials.View, Testimonials.Create, Testimonials.Edit, Testimonials.Delete],
        ["Permissions.Content.Manage"] = [Content.View, Content.Edit],
        ["Permissions.Settings.Manage"] = [Settings.View, Settings.Edit],
        ["Permissions.Reviews.Manage"] = [Reviews.View, Reviews.Approve, Reviews.Delete],
        ["Permissions.Messages.Manage"] = [Messages.View, Messages.Delete],
        ["Permissions.Users.Manage"] = [Users.View, Users.Edit],
        ["Permissions.Roles.Manage"] = [Roles.View, Roles.Create, Roles.Edit, Roles.Delete]
    };
}