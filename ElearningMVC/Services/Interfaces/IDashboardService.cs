
namespace ElearningMvc.Services.Interfaces;

public interface IDashboardService
{
    /// <summary>Everything the admin dashboard shows, except the links of the attention items (built by the controller).</summary>
    Task<AdminDashboardVM> GetAdminDashboardAsync(CancellationToken ct = default);
}
