namespace ElearningMvc.ViewModels.Dashboard;

/// <summary>A record, so the controller can add the attention items with a <c>with</c> expression.</summary>
public sealed record AdminDashboardVM
{
    public DashboardVM Stats { get; init; } = new();
    public int PublishedCourses { get; init; }
    public int ThisMonthEnrollments { get; init; }
    public int LastMonthEnrollments { get; init; }
    public string? TopCourseThisMonth { get; init; }
    public int InstructorsWithoutCoursesCount { get; init; }
    public int? OldestUnreadDays { get; init; }
    public IReadOnlyList<HeatmapDayVM> Days { get; init; } = [];
    public IReadOnlyList<HeatmapRowVM> HeatmapRows { get; init; } = [];
    public IReadOnlyList<DashboardAttentionItemVM> AttentionItems { get; init; } = [];

    // Inputs for the attention items and the aside card.
    public IReadOnlyList<string> EmptyCategoryNames { get; init; } = [];
    public IReadOnlyList<(int Id, string FullName)> IdleInstructors { get; init; } = [];
    public IReadOnlyList<int> CalendarLevels { get; init; } = [];
    public int CalendarTodayCell { get; init; }
    public (DateTime Day, int Count)? BusiestDay { get; init; }
}
