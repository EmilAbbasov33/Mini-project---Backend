using ElearningMvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElearningMvc.Controllers;

public class TeamController(IInstructorService instructorService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var instructors = await instructorService.GetAllInstructorsAsync(ct);
        return View(instructors);
    }
}
