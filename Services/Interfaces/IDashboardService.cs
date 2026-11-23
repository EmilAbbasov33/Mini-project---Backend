using ElearningMvc.Models.ViewModels;

namespace ElearningMvc.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardStatsAsync(CancellationToken ct = default);
}
