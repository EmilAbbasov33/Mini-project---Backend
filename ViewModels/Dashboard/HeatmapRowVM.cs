namespace ElearningMvc.ViewModels.Dashboard;

public sealed record HeatmapRowVM(int CourseId, string CourseTitle, int Total, IReadOnlyList<int> Counts);
