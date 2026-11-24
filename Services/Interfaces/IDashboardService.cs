
namespace ElearningMvc.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardVM> GetDashboardStatsAsync(CancellationToken ct = default);
}
