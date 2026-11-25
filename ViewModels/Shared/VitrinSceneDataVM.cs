namespace ElearningMvc.ViewModels.Shared;

public sealed class VitrinSceneDataVM
{
    public IReadOnlyList<int>? CalendarLevels { get; init; }
    public int CalendarTodayCell { get; init; } = -1;
    public int VisibleCourses { get; init; }
    public int HiddenCourses { get; init; }
    public int TotalCategories { get; init; }
    public int EmptyCategories { get; init; }
    public int TotalInstructors { get; init; }
    public int HomeInstructors { get; init; }
    public int UnreadMessages { get; init; }
    public int ActiveEnrollments { get; init; }
    public int CompletedEnrollments { get; init; }
    public int CancelledEnrollments { get; init; }
    public int ActiveUserRolesCount { get; init; }
    public int GrantedPermissions { get; init; }
    public int TotalPermissions { get; init; }
    public int ActiveSlides { get; init; }
    public int ActiveFeatures { get; init; }
    public int TotalTestimonials { get; init; }
    public bool HasPhone { get; init; }
    public bool HasEmail { get; init; }
    public bool HasAddress { get; init; }
    public bool HasTwitter { get; init; }
    public bool HasFacebook { get; init; }
    public bool HasYoutube { get; init; }
    public bool HasLinkedin { get; init; }
}
