using ElearningMvc.Security;
using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Permissions.AdminPanel)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = await dashboardService.GetDashboardStatsAsync(ct);
        return View(model);
    }
}
