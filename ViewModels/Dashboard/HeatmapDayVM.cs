namespace ElearningMvc.ViewModels.Dashboard;

public sealed record HeatmapDayVM(int DayNumber, bool IsMonthStart, bool IsWeekend, DateTime Date);
