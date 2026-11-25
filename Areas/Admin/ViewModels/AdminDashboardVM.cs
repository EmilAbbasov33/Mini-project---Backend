namespace ElearningMvc.Areas.Admin.ViewModels;

public sealed record DashboardAttentionItem(string Text, string ActionText, string Url, bool IsUrgent);

public sealed record HeatmapDay(int DayNumber, bool IsMonthStart, bool IsWeekend, DateTime Date);

public sealed record HeatmapRow(int CourseId, string CourseTitle, int Total, IReadOnlyList<int> Counts);

public sealed class AdminDashboardVM
{
    public DashboardVM Stats { get; init; } = new();
    public int PublishedCourses { get; init; }
    public int ThisMonthEnrollments { get; init; }
    public int LastMonthEnrollments { get; init; }
    public string? TopCourseThisMonth { get; init; }
    public int InstructorsWithoutCoursesCount { get; init; }
    public int? OldestUnreadDays { get; init; }
    public IReadOnlyList<HeatmapDay> Days { get; init; } = [];
    public IReadOnlyList<HeatmapRow> HeatmapRows { get; init; } = [];
    public IReadOnlyList<DashboardAttentionItem> AttentionItems { get; init; } = [];
}
