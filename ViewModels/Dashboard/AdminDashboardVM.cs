namespace ElearningMvc.ViewModels.Dashboard;

public sealed class AdminDashboardVM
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
}
